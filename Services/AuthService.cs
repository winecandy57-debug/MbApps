using Microsoft.Maui.Devices.Sensors;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.Services;
using SalesSmartApp.Services.Network;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using SQLitePCL;
using System.Data;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Runtime.Intrinsics.Arm;
using System.Text;

public class AuthService : IAuthCoreService
{
    private readonly HttpClient _httpClient;
    private readonly ILiteServices _liteServices;
    private readonly string _baseUrl = "https://localhost:5146/";
    //private string _jwtToken = string.Empty; 
    #pragma warning disable IDE0044
    private string _jwtToken = string.Empty;
    #pragma warning restore IDE0044
    public static class ApiChecker
    {

        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static async Task<bool> IsApiAvailableAsync(string apiUrl)
        {
            try
            {
                var response = await _httpClient.GetAsync(apiUrl);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false; // Any error (timeout, DNS, etc.) means API is not available
            }
        }
    }
    #pragma warning disable IDE0290
    public AuthService(HttpClient httpClient, ILiteServices liteServices)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _liteServices = liteServices ?? throw new ArgumentNullException(nameof(liteServices));
    }
    #pragma warning restore IDE0290
    public string GetToken() => _jwtToken;
    // Helper to safely show alerts on UI thread (guards against null MainPage)
    private static Task ShowAlertAsync(string title, string message)
    {
        var page = Application.Current?.MainPage;
        if (page == null)
        {
            Debug.WriteLine($"{title}: {message}");
            return Task.CompletedTask;
        }

        // Invoke on UI thread and return the Task so callers can await
        return MainThread.InvokeOnMainThreadAsync(() => page.DisplayAlert(title, message, "OK"));

    }
    // Overload that accepts a custom cancel/ok label (many calls used 3 args)
    private static Task ShowAlertAsync(string title, string message, string cancel)
    {
        var page = Application.Current?.MainPage;
        if (page == null)
        {
            Debug.WriteLine($"{title}: {message}");
            return Task.CompletedTask;
        }

        return MainThread.InvokeOnMainThreadAsync(() => page.DisplayAlert(title, message, cancel));
    }
    #region DeliveryMan Area....
    public async Task<string> ChkValidUser(string username)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Data Not Found";

            if (NetworkHelper.IsConnected())
            {
                var encodedUser = Uri.EscapeDataString(username);

                var response = await _httpClient.GetAsync(
                    $"{APIs.ChkValidUser}?email={encodedUser}");


                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadAsStringAsync();

                return "Data Not Found";
            }
            return "Data Not Found (Offline)";
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"HTTP Error: {ex.Message}");
            await ShowAlertAsync("Error", "Server Connection Failed");
            return "Server Connection Failed";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unexpected Error: {ex}");
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return "Unexpected Error";
        }
    }
    public async Task<string> AuthenticateUser(LoginModel loginModel)
    {
        if (NetworkHelper.IsConnected())
        {
            var url = $"{APIs.AuthenticateUser}";
            var serializedStr = JsonConvert.SerializeObject(loginModel);
            var content = new StringContent(serializedStr, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                var userLogin = new TblUserMaster
                {
                    Username = loginModel.Username,
                    Password = loginModel.Password, // password will be hashed inside SaveUserLoginAsync
                    FirstName = "", // If you don't have, keep empty
                    LastName = "",
                    Contact = "",
                    Role = loginModel.Role,
                    UserId = loginModel.UserId// If you get role after login, you can fill this
                };
                return result;
            }
            else
            {
                return "Authentication failed";
               
            }
        }
        else
        {
            return "No network connection";
        }
    }
    public async Task<(bool IsSuccess, string ErrorMessage)> RegisterUser(RegisterModel registerModel)
    {
        try
        {
            if (NetworkHelper.IsConnected())
            {
                string errorMessage = string.Empty;
                bool isSuccess = false;

                var url = APIs.RegisterUser;
                var serializedStr = JsonConvert.SerializeObject(registerModel);
                var response = await _httpClient.PostAsync(url, new StringContent(serializedStr, Encoding.UTF8, "application/json"));

                if (response.IsSuccessStatusCode)
                {
                    isSuccess = true;
                }
                else
                {
                    errorMessage = await response.Content.ReadAsStringAsync();
                }

                return (isSuccess, errorMessage);


            }
            else
            {
                var offlineUser = new TblUserMaster
                {
                    UserId = registerModel.UserId ?? Guid.NewGuid().ToString(),
                    FirstName = registerModel.Name,
                    LastName = registerModel.Surname,
                    Contact = registerModel.Contact,
                    Username = registerModel.Username,
                    Password = registerModel.Password,
                    Role = registerModel.Role ?? "OfflineUser"
                };

                return (true, "Saved offline due to no internet.");
            }
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string Massage;

            if (se.SocketErrorCode == SocketError.ConnectionRefused)
                Massage = "Unable to connect to server. Please contact Admin.";
            else
                Massage = "Network error: " + se.Message;

            await ShowAlertAsync("Error", Massage);

            return (true, "Saved offline due to no internet.");
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return (true, "Saved offline due to no internet.");

        }

    }
    public async Task<string> SearchChallan(MainChallanDt mainDt, string userId)
    {
        try
        {
            if (!NetworkHelper.IsConnected())
                return "Data Not Found (Offline)";

            string dateParam = Uri.EscapeDataString(
                mainDt.ChallanDt?.ToString("yyyy-MM-dd HH:mm:ss.fff") ?? "");

            var url = $"{APIs.SearchChallan}?ChallanDt={dateParam}&UserId={userId}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return "Data Not Found";

            var jsonString = await response.Content.ReadAsStringAsync();

            var challanList =
                System.Text.Json.JsonSerializer.Deserialize<List<OnlChlnMnX>>(
                    jsonString,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            var challan = challanList?.FirstOrDefault();

            if (challanList == null || challanList.Count == 0)
                return "Data Not Found";

            await _liteServices.SaveMainChallan(challanList);
            var challanNos = challanList
                .Where(x => !string.IsNullOrWhiteSpace(x.ChallanNo))
                .Select(x => x.ChallanNo)
                .Distinct()
                .ToList();

            // 3️⃣ Download Party for ALL challans
            var parties = await DownloadParty(challanNos);
            // await _liteServices.SaveParty(parties);

            // 4️⃣ Download Product for ALL challans
            
                var products = await DownloadProduct(challanNos);
                // await _liteServices.SaveProduct(products);
           
            return jsonString;
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string message = se.SocketErrorCode == SocketError.ConnectionRefused
                ? "Unable to connect to server. Please contact Admin."
                : "Network error: " + se.Message;

            await ShowAlertAsync("Error", message);
            return "Data Not Found";
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return "Data Not Found";
        }
    }
    #region
    public async Task<string> GetPartyDetails(string ChallanNo)
    {
        try
        {
            string ChallanParam = Uri.EscapeDataString(ChallanNo);
            var url = $"{APIs.GetPartyDetails}?challanNo={ChallanParam}";
            var response = await _httpClient.GetAsync(url);

            if (response != null && response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();

                var partyList = JsonConvert.DeserializeObject<List<PartyDetailsX>>(jsonString);

                if (partyList != null && partyList.Count > 0)
                {
                    //await _liteServices.SaveLocPty(partyList);
                    // await _liteServices.GetPartyDetailsByChallanAsync(ChallanParam);
                }

                return jsonString;
            }
            else
            {
                return "Data Not Found";
            }
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string Massage;

            if (se.SocketErrorCode == SocketError.ConnectionRefused)
                Massage = "Unable to connect to server. Please contact Admin.";
            else
                Massage = "Network error: " + se.Message;

            await ShowAlertAsync("Error", Massage);

            return "Data Not Found";
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return "Data Not Found";

        }

    }
    public async Task<string> SaveImeageInFolder(string inv, Stream Imeage, string DocNm, string DocType, string CommonCd)// save stampCopy in web folder and Database
    {
        string result = string.Empty;
        try
        {
            var url = $"{APIs.SaveStampC}";
            var entBy = Setting.UserBasicDetails?.UserID ?? string.Empty;

            var content = new MultipartFormDataContent
        {
        { new StringContent(inv ?? string.Empty), "DocNo" },
        { new StringContent(entBy), "EntBy" },
        { new StringContent(DocType ?? string.Empty), "DocFileType" },
        { new StreamContent(Imeage ?? Stream.Null), "FileData", "image.jpg" },
        { new StringContent(DocNm ?? string.Empty), "DocNm" },
        { new StringContent(CommonCd ?? string.Empty), "CommonCd" }
        };

            var response = await _httpClient.PostAsync(url, content);
            result = await response.Content.ReadAsStringAsync();
            return result;
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string message = se.SocketErrorCode == SocketError.ConnectionRefused
                ? "Unable to connect to server. Please contact Admin."
                : "Network error: " + se.Message;

            await ShowAlertAsync("Error", message);
            return result;
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return result;

        }



    }
    public async Task<string> IsValidAccessUser(string UserId, string Role) // chack first is user valid 
    {
        try
        {
            UserId = Uri.EscapeDataString(UserId);
            Role = Uri.EscapeDataString(Role);
            var url = $"{APIs.IsvalidUser}?UserId={UserId}&Role={Role}";
            var response = await _httpClient.GetAsync(url);
            if (response != null && response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                return "Data Not Found";
            }
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string message;

            if (se.SocketErrorCode == SocketError.ConnectionRefused)
                message = "Unable to connect to server. Please contact Admin.";
            else
                message = "Network error: " + se.Message;

            await ShowAlertAsync("Error", message);

            return "Data Not Found";
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message, "OK");
            return "Data Not Found";

        }
    }
    public async Task<string> PartyLoginLogOut(string userId, string partyName, string commonCd, string location, DateTime login, DateTime logOut)
    {
        string result = string.Empty;
        try
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(partyName) || string.IsNullOrWhiteSpace(location))
                return "Data is Invalid!";

            var url = $"{APIs.PartyLoginlogOut}";

            var payload = new
            {
                UserId = userId,
                PartyName = partyName,
                CommonCd = commonCd,
                Location = location,
                SignIn = login,
                SignOut = logOut
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            result = await response.Content.ReadAsStringAsync();

            return result;
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string message;

            if (se.SocketErrorCode == SocketError.ConnectionRefused)
                message = "Unable to connect to server. Please contact Admin.";
            else
                message = "Network error: " + se.Message;

            await ShowAlertAsync("Error", message);

            return result;
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return result;
        }

    }
    public async Task<List<ShowLoadProduct>> LoadProdAsync(string challanNo)
    {
        if (string.IsNullOrWhiteSpace(challanNo))
            return new List<ShowLoadProduct>();

        try
        {
            var url =
                $"{APIs.ShowLoadPoduct}?challanNo={Uri.EscapeDataString(challanNo)}";

            // ✅ POST with EMPTY BODY
            var response = await _httpClient.PostAsync(
                url,
                new StringContent(string.Empty)
            );

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return new List<ShowLoadProduct>();
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ShowLoadProduct>>(json)
                   ?? new List<ShowLoadProduct>();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
            return new List<ShowLoadProduct>();
        }
    }
    #endregion

    #region SalesMan Area...
    public async Task<string> SalesGraph(string salesMan, DateOnly FromDt, DateOnly ToDt)
    {
        string result = string.Empty;
        try
        {
            if (string.IsNullOrWhiteSpace(salesMan))
                return "Data is Invalid!";

            var url = $"{APIs.GraphDt}";
            var payload = new
            {
                salesMan = salesMan,
                FromDt = FromDt,
                ToDt = ToDt
            };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            result = await response.Content.ReadAsStringAsync();

            return result;
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
        {
            string message = se.SocketErrorCode == SocketError.ConnectionRefused
                ? "Unable to connect to server. Please contact Admin."
                : "Network error: " + se.Message;

            await ShowAlertAsync("Error", message);
            return result;
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return result;
        }
    }

    public async Task<List<string>> GetPartyLicSaleOrder(string CommonCd)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CommonCd))
                return new List<string>();

            var url = $"{APIs.GetLicNoSalesOrder}?CommonCd={Uri.EscapeDataString(CommonCd)}";
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var list = JsonConvert.DeserializeObject<List<string>>(json);
                return list ?? new List<string>();
            }

            // If API failed, return empty list (optionally fallback to local storage)
            return new List<string>();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
            return new List<string>();
        }
    }
    #endregion
    #endregion


    //#region

    #region Download Delivery

    public async Task<List<OnlChlnPtyX>> DownloadParty(List<string> challanNos)
    {
        if (challanNos == null || challanNos.Count == 0)
            return new List<OnlChlnPtyX>();

        try
        {
            var url = APIs.DownLoadPartyChallan;

            // ✅ Send ALL challan numbers in body
            var content = new StringContent(
                JsonConvert.SerializeObject(challanNos),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                return new List<OnlChlnPtyX>();

            var json = await response.Content.ReadAsStringAsync();

            var partyList = JsonConvert.DeserializeObject<List<OnlChlnPtyX>>(json)
                            ?? new List<OnlChlnPtyX>();

            // ✅ Save once
            await _liteServices.SavePartyChallan(partyList);

            return partyList;
        }
        catch
        {
            return new List<OnlChlnPtyX>();
        }
    }


    public async Task<List<OnlChlnPrdX>> DownloadProduct(List<string> challanNos)
    {
        if (challanNos == null || challanNos.Count == 0)
            return new List<OnlChlnPrdX>();

        try
        {
            var url = APIs.DownLoadProductChallan;

            // ✅ Send ALL challanNos in body
            var content = new StringContent(
                JsonConvert.SerializeObject(challanNos),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return new List<OnlChlnPrdX>();
            }

            var json = await response.Content.ReadAsStringAsync();

            var productList = JsonConvert.DeserializeObject<List<OnlChlnPrdX>>(json)
                              ?? new List<OnlChlnPrdX>();

            // ✅ Save once
            await _liteServices.SaveProductChallan(productList);

            return productList;

        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
            return new List<OnlChlnPrdX>();
        }
    }

    #endregion


    //#region DownloadSalesMan
    //public async Task<List<SMBeatX>> DownloadSMBeatDay(string smCode, DateOnly beatDate)
    //{
    //    try
    //    {
    //        var url = $"{APIs.DSMTodaybeat}?smCode={smCode}&beatDate={beatDate:yyyy-MM-dd}";

    //        var response = await _httpClient.GetAsync(url);

    //        if (!response.IsSuccessStatusCode)
    //        {
    //            var err = await response.Content.ReadAsStringAsync();
    //            await ShowAlertAsync("API Error", err);
    //            return new List<SMBeatX>();
    //        }

    //        var json = await response.Content.ReadAsStringAsync();

    //        var beatList = JsonConvert.DeserializeObject<List<SMBeatX>>(json)
    //                       ?? new List<SMBeatX>();

    //        // Save directly
    //        await _liteServices.SaveBeatDays(beatList);

    //        return beatList;
    //        DownloadSMOutstanding(beatList.Commoncd);
    //    }
    //    catch (HttpRequestException ex)
    //    {
    //        await ShowAlertAsync("Network Error", ex.Message);
    //        return new List<SMBeatX>();
    //    }
    //    catch (JsonException ex)
    //    {
    //        await ShowAlertAsync("JSON Error", ex.Message);
    //        return new List<SMBeatX>();
    //    }
    //    catch (Exception ex)
    //    {
    //        await ShowAlertAsync("Unexpected Error", ex.Message);
    //        return new List<SMBeatX>();
    //    }
    //}

    #region DownloadSalesMan

    public async Task<List<SMBeatX>> DownloadSMBeatDay(string smCode, DateOnly beatDate)
    {
        try
        {
            var url = $"{APIs.DSMTodaybeat}?smCode={smCode}&beatDate={beatDate:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return new List<SMBeatX>();
            }

            var json = await response.Content.ReadAsStringAsync();

            var beatList = JsonConvert.DeserializeObject<List<SMBeatX>>(json)
                           ?? new List<SMBeatX>();

            // Save Beat Data
            await _liteServices.SaveBeatDays(beatList);

            // 🔹 Extract CommonCd list
            var commonCdList = beatList
                .Where(x => !string.IsNullOrWhiteSpace(x.CommonCd))
                .Select(x => x.CommonCd)
                .Distinct()
                .ToList();

            // 🔹 Call Outstanding API
            await DownloadSMOutstanding(commonCdList);

            DownloadProduct();
            DownloadCostCenter();
            DownloadLicDt();
            DownloadPartyDetailsX();
            GetPrinciples();
            DounloadOutstandingSummary();

            return beatList;
        }
        catch (HttpRequestException ex)
        {
            await ShowAlertAsync("Network Error", ex.Message);
            return new List<SMBeatX>();
        }
        catch (JsonException ex)
        {
            await ShowAlertAsync("JSON Error", ex.Message);
            return new List<SMBeatX>();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
            return new List<SMBeatX>();
        }

        
    }
    public async Task DownloadProduct()
    {
        try
        {
            var response = await _httpClient.GetAsync(APIs.DProductDt);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return;
            }

            var json = await response.Content.ReadAsStringAsync();

            var productList = JsonConvert.DeserializeObject<List<ProductMasterX>>(json)
                              ?? new List<ProductMasterX>();

            // Save product data
            await _liteServices.SaveProductMaster(productList);

            return;
        }
        catch (HttpRequestException ex)
        {
            await ShowAlertAsync("Network Error", ex.Message);
        }
        catch (JsonException ex)
        {
            await ShowAlertAsync("JSON Error", ex.Message);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
        }
        
    }

    public async Task DownloadSMOutstanding(List<string> commonCdList)
    {
        try
        {
            if (commonCdList == null || commonCdList.Count == 0)
                await ShowAlertAsync("System Admin Alert", "Something went wrong. Please contact the system administrator.");

            string userId = Setting.UserBasicDetails.UserID;

            var jsonBody = JsonConvert.SerializeObject(commonCdList);

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var url = $"{APIs.DOutstandingforsm}?smcode={userId}";

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                 
            }

            var json = await response.Content.ReadAsStringAsync();
            var outstandingList = JsonConvert.DeserializeObject<List<OutStanding>>(json)
                                  ?? new List<OutStanding>();

            await _liteServices.SaveOutstanding(outstandingList);


        }
        catch (Exception ex)
        {
            await ShowAlertAsync("System Admin Alert", "Something went wrong. Please contact the system administrator."+ ex.Message);

        }
        
    }

    public async Task DownloadLicDt()
    {
        try
        {
            var url = $"{APIs.DLicDt}?smcode={Setting.UserBasicDetails.UserID}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return;
            }

            var json = await response.Content.ReadAsStringAsync();

            var LIclist = JsonConvert.DeserializeObject<List<PartyLicencesX>>(json)
                                  ?? new List<PartyLicencesX>();

            await _liteServices.SavePartyLicDt(LIclist);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
        
    }

    public async Task DownloadCostCenter()
    {
        try
        {
            var response = await _httpClient.GetAsync(APIs.DPrinciTypes);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", err);
                return;
            }
            var json = await response.Content.ReadAsStringAsync();
            var beatList = JsonConvert.DeserializeObject<List<CostCenterMasterX>>(json)
                           ?? new List<CostCenterMasterX>();
            // Save Beat Data
            await _liteServices.SavePrinciType(beatList);
        }
        catch (HttpRequestException ex)
        {
            await ShowAlertAsync("Network Error", ex.Message);
        }
        catch (JsonException ex)
        {
            await ShowAlertAsync("JSON Error", ex.Message);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Unexpected Error", ex.Message);
        }
    }
    public async Task DownloadPartyDetailsX()
    {
        try
        {
            var url = $"{APIs.DownLoadPartyDetailsx}?smcd={Setting.UserBasicDetails.UserID}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", error);
                return;
            }

            var json = await response.Content.ReadAsStringAsync();

            var PartyList = JsonConvert.DeserializeObject<List<PartyDetailsX>>(json)
                            ?? new List<PartyDetailsX>();

            await _liteServices.SavePartyDeTails(PartyList);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
    }

    public async Task GetPrinciples()
    {
        try
        {
            var url = $"{APIs.DPrinci}?smCode={Setting.UserBasicDetails.UserID}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return;

            var json = await response.Content.ReadAsStringAsync();
            string SmCode = Setting.UserBasicDetails.UserID;    
            var princiList = JsonConvert.DeserializeObject<List<string>>(json)
                             ?? new List<string>();

            await _liteServices.SavePrinci(princiList, SmCode);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
    }
    public async Task DounloadOutstandingSummary()
    {
        string superCd = await _liteServices.GetSuperCd(Setting.UserBasicDetails.UserID);

        try
        {
            var url = $"{APIs.DOutStandIng}?smcode={Setting.UserBasicDetails.UserID}&SuperCd={superCd}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                await ShowAlertAsync("API Error", error);
                return;
            }

            var json = await response.Content.ReadAsStringAsync();

            var summaryList = JsonConvert.DeserializeObject<List<OutStandingSummary>>(json)
                              ?? new List<OutStandingSummary>();

            await _liteServices.SaveOutStandingSummary(summaryList);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", ex.Message);
        }
    }
    #endregion
    //#endregion

}