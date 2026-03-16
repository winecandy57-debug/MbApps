using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Maui.Storage;
using Microsoft.Extensions.DependencyInjection;
using SalesSmartApp.Models;
using SalesSmartApp.Services;
using SalesSmartApp.Pages.Delivery;
using SalesSmartApp.Pages.Sales;

namespace SalesSmartApp.Pages
{
    public partial class Login : ContentPage
    {
        private readonly IAuthService _authService;
        private LoginModel loginModel = new();

        // Parameterless constructor required by XAML loader — resolve from DI
        public Login() : this(MauiProgram.Services.GetRequiredService<IAuthService>())
        {
        }

        public Login(IAuthService authService)
        {
            InitializeComponent(); // ✅ Keep this
            _authService = authService;
            BindingContext = loginModel; // Bind LoginModel to XAML
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await AutoLoginAsync();
        }

        private async Task AutoLoginAsync()
        {
            try
            {
                var storedData = await SecureStorage.GetAsync("UserBasicDetails");
                if (string.IsNullOrWhiteSpace(storedData)) return;

                var user = JsonConvert.DeserializeObject<UserBasicDetails>(storedData);
                if (user == null || string.IsNullOrWhiteSpace(user.Role)) return;

                Setting.UserBasicDetails = user;

                await Task.Delay(100); // Optional: wait briefly for UI

                await NavigateByRoleAsync(user.Role);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            try
            {
                var response = await _authService.AuthenticateUser(loginModel);

                if (string.IsNullOrWhiteSpace(response))
                {
                    await DisplayAlert("Error", "Empty login response", "OK");
                    return;
                }

                var json = JObject.Parse(response);

                // Adjusted parsing to match your JSON structure
                var userToken = json["user"] ?? json; // fallback if response is flat
                var userId = userToken?["userId"]?.ToString();
                var username = userToken?["username"]?.ToString();
                var role = userToken?["role"]?.ToString();

                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(role))
                {
                    await DisplayAlert("Error", "Invalid login response", "OK");
                    return;
                }

                var userDetails = new UserBasicDetails
                {
                    UserID = userId,
                    Username = username,
                    Role = role
                };

                // Store securely
                await SecureStorage.SetAsync("UserBasicDetails",
                    JsonConvert.SerializeObject(userDetails));

                Setting.UserBasicDetails = userDetails;
                await NavigateByRoleAsync(role);
            }
            catch (JsonException jex)
            {
                await DisplayAlert("Login Failed", $"Invalid JSON: {jex.Message}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Login Failed", ex.Message, "OK");
            }
        }

        private async void OnUsernameUnfocused(object sender, FocusEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(loginModel.Username)) return;

            try
            {
                var response = await _authService.ChkValidUser(loginModel.Username);

                if (string.IsNullOrWhiteSpace(response)) return;

                // Deserialize JSON from your API response
                var json = JObject.Parse(response);
                var validUserToken = json["user"] ?? json; // fallback if flat
                var userId = validUserToken?["userId"]?.ToString();
                var role = validUserToken?["role"]?.ToString();

                if (!string.IsNullOrWhiteSpace(userId))
                    loginModel.UserId = userId;

                if (!string.IsNullOrWhiteSpace(role))
                    loginModel.Role = role;
            }
            catch (JsonException jex)
            {
                Console.WriteLine($"JSON Parsing Error: {jex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex}");
            }
        }

        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("/registration");
        }

        // Updated to return Task and await navigation to surfacing errors
        //private async Task NavigateByRoleAsync(string role)
        //{
        //    try
        //    {
        //        // Navigate based on role
        //        switch (role)
        //        {
        //            case "Delivery-Man":
        //                await Shell.Current.GoToAsync("MainDelivery");
        //                break;
        //            case "Salesman":
        //                await Shell.Current.GoToAsync("SalesMain");
        //                break;
        //            case "Admin":
        //                await Shell.Current.GoToAsync("/admin");
        //                break;
        //            default:
        //                await Shell.Current.GoToAsync("/login");
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log or show navigation error for diagnostics
        //        Console.WriteLine($"Navigation failed for role '{role}': {ex}");
        //    }
        //}

        //private async Task NavigateByRoleAsync(string role)
        //{
        //    string route = role switch
        //    {
        //        "Delivery-Man" => nameof(MainDelivery),
        //        "Salesman" => nameof(SalesMain),
        //        _ => nameof(Login)
        //    };

        //    await Shell.Current.GoToAsync($"//{route}");
        //}

        private async Task NavigateByRoleAsync(string role)
        {
            var shell = (AppShell)Application.Current.MainPage;

            shell.ShowMainMenu(role);

            await Task.CompletedTask;
        }
    }
}
