using SalesSmartApp;
using SalesSmartApp.Services;
using SalesSmartApp.Services.SyncService;

namespace SalesSmartApp;


public partial class App : Application
{
    private readonly ISyncService _syncService;

    public App(
        IAuthService authService,
        ISyncService syncService)
    {
        InitializeComponent();
        MainPage = new AppShell(authService);

        _syncService = syncService;
    }

    protected override void OnStart()
    {
        // Optional: first launch
        StartSync();
    }

    protected override void OnResume()
    {
        // IMPORTANT: resumes after background
        StartSync();
    }

    protected override void OnSleep()
    {
        // stop loop when app goes background
        _syncService.StopAutoSync();
    }

    private void StartSync()
    {
        // fire & forget (safe)
        _ = Task.Run(async () =>
        {
            await _syncService.StartAutoSyncAsync();
        });
    }
}


