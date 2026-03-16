using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
//using CommunityToolkit.Maui;
using Camera.MAUI;
using SalesSmartApp.Pages.Delivery;
using SalesSmartApp.Pages.Sales;
using SalesSmartApp.Services;
using SalesSmartApp.Services.Network;
using SalesSmartApp.Services.SyncService;
using SalesSmartApp.SqlLiteDB;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using SalesSmartApp.ViewModels;

namespace SalesSmartApp
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                //.UseMauiCommunityToolkit()
                .UseMauiCameraView()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ================= SQLITE CONFIG =================
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "localdata.db");

            builder.Services.AddDbContext<SqliteDbContext>(options =>
            {
                options.UseSqlite(
                    $"Data Source={dbPath};Mode=ReadWriteCreate;Cache=Shared;"
                );
            });

            // ================= NETWORK =================
            builder.Services.AddSingleton<INetworkService, NetworkService>();

            // ================= HTTP CLIENT =================
//            builder.Services.AddHttpClient<IAuthCoreService, AuthService>(client =>
//            {
//                client.Timeout = TimeSpan.FromMinutes(5);

//#if DEBUG
//#if ANDROID
//                client.BaseAddress = new Uri("http://192.168.137.1:5146/");
//#else
//                client.BaseAddress = new Uri("https://localhost:7280/");
//#endif
//#else
//                client.BaseAddress = new Uri("https://192.168.90.115/");
//#endif
//            })
//#if ANDROID && DEBUG
//            .ConfigurePrimaryHttpMessageHandler(() =>
//                new HttpClientHandler
//                {
//                    ServerCertificateCustomValidationCallback =
//                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
//                });
//#else
//            ;
//#endif

            // ================= PAGES =================
            builder.Services.AddTransient<MainDelivery>();
            builder.Services.AddTransient<PartyChallan>();
            builder.Services.AddTransient<ReturnChallan>();
            builder.Services.AddTransient<SalesMain>();
            builder.Services.AddTransient<SalesOrder>();

            // ================= VIEW MODELS =================
            builder.Services.AddTransient<MainDeliveryViewModel>();
            builder.Services.AddTransient<PartyChallanViewModel>();
            builder.Services.AddTransient<ReturnChallanViewModel>();
            builder.Services.AddTransient<SalesOrderViewModel>();
            builder.Services.AddTransient<SalesMainViewModel>();

            // ================= OTHER SERVICES =================
            builder.Services.AddSingleton<DataTransferPageToPage>();
            builder.Services.AddSingleton<IPaiChart, PaiChartServices>();
            builder.Services.AddSingleton<PartyService>();
            builder.Services.AddScoped<ILiteServices, LiteServices>();
            builder.Services.AddScoped<ISyncService, SyncService>();

            // ================= AUTH RESOLVER =================
            builder.Services.AddScoped<IAuthService, ServiceResolver>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // ================= SQLITE INITIALIZATION =================
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SqliteDbContext>();

                try
                {
                    db.Database.EnsureCreated();
                    db.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
                    db.Database.ExecuteSqlRaw("PRAGMA busy_timeout = 10000;");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SQLite initialization failed: {ex.Message}");
                }
            }

            Services = app.Services;

            return app;
        }
    }
}
