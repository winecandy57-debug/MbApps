
namespace SalesSmartApp.Pages;

public partial class settingpage : ContentPage
{
    public settingpage()
    {
        InitializeComponent();
    }
	 // Theme Switch
    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        if (e.Value)
            Application.Current.UserAppTheme = AppTheme.Dark;
        else
            Application.Current.UserAppTheme = AppTheme.Light;
    }

    // Logout
    public async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (!confirm)
            return;

        // clear saved data
        SecureStorage.RemoveAll();
        Preferences.Clear();

        // show login screen again
        var shell = (AppShell)Application.Current.MainPage;
        shell.ShowLogin();
    }

}