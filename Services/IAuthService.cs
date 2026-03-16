using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using System.Data;

namespace SalesSmartApp.Services
{
    public interface IAuthService//InterFace
    {
        public Task<string> AuthenticateUser(LoginModel loginModel);
        //public Task<(bool IsSuccess, string ErrorMassage)> RegisterUser(RegisterModel registerModel);
        public Task<(bool IsSuccess, string ErrorMessage)> RegisterUser(RegisterModel registerModel);
        public Task<string> SearchChallan(MainChallanDt MainDt, string UserId);
        public Task<string> GetPartyDetails(string ChallanNo);
        public Task<string> ChkValidUser(string Username);//cheack If user Is valid or not
                                                          //Task<string> UpdateUsingRequestMessageAsync(SrUpdateDto dto);
                                                          //Task<string> IsValidChln(string ChallanNo, DateTime? ChallanDt,string Role);//show partyWise data 
                                                          //Task<string> UpdateStartChallan(string ChallanNo, string massage, DateTime? ChallanDt);//update challan Start and end 
                                                          //Task<string> updatePtystr(string challanNo, string message, string? CommonCd);//update party start and end 
                                                          //Task<string> ReturnOrder(string ChallanNo, DateTime? ChallanDt, string inv, string Message);//return Full or inv Order

        //Task<string> BrkgShowDt(BrkgReq brkgReq);// Show break botel
        //Task<string> SaveBrkg(SaveBrkg saveBrkg);// save break botel
        // Task<List<DlvReport>> DlvPtyRpt(string ChallanNo, DateOnly? ChallanDt);//DlvReport not complete
        //Task<List<DlvReport>> DlvProd(DateOnly? ChallanDt, string ChallanNo, string CommonCd);
        Task<string> SaveImeageInFolder(string inv, Stream Imeage, string DocNm, string DocType, string CommonCd);//save stamp Copy
                                                                                                                  //Task<byte[]> ShowInvNos(string inv);//show inv imeage save in database
                                                                                                                  // Task<List<PartyDt>> PartyDetails(string UserId);// rtn party name and CommonCd
                                                                                                                  //Task<string> SaveDocInFolder(string CommonCd, Stream Imeage, string DocNm, string DocType, DateOnly ExpDt); //save the doc like lic and pochpauti And fassi
                                                                                                                  //Task<List<PartyDt>> ChallanDtandNo();//ChallanNo and ChallanDt 
                                                                                                                  //Task<string> IsValidAccessUser(string UserId, string Role);//cheak first User is valid or not 
                                                                                                                  //Task<List<MenuModel>> Allmenu(string UserId);//show all menu
                                                                                                                  //Task<string> SaveAccess(List<AccessMenuDto> accessMenus);// save the menuAccess 
        Task<string> PartyLoginLogOut(string UserId, string PartyName, string CommonCd, string Location, DateTime Login, DateTime LogOut);
        // public async Task<string> SaveDocAsync(Stream Imeage, string DocNm, string DocType, string CommonCd, DateTime ExpDt);
        //Task<List<RtnOrder>> ReturnOrder(string challanNo, string commonCd);
        //Task<bool> SaveReturnChallan(List<RequestRTnDt> orders);
        Task<List<ShowLoadProduct>> LoadProdAsync(string challanNo);

        /////////////////////////////Salesman Area /////////////////////////

        Task<string> SalesGraph(string salesMan, DateOnly FromDt, DateOnly ToDt);
        //Task<List<PartyLicencesX>> GetPartyLicSaleOrder(string CommonCd);
        Task<List<string>> GetPartyLicSaleOrder(string CommonCd);

        ////////salesman /////////////
         Task<List<SMBeatX>> DownloadSMBeatDay(string smCode, DateOnly beatDate);
    }
}
