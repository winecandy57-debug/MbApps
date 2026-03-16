using SalesSmartApp.Pages;
using SalesSmartApp.Pages.Delivery;
using SalesSmartApp.Pages.Sales;
using SalesSmartApp.Services;
using System.Reflection.Emit;
namespace SalesSmartApp
{
    public partial class AppShell : Shell
    {
        private readonly IAuthService _authService;

        public AppShell(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            ShowLogin();
            RegisterRoutes();

            FlyoutHeader = new StackLayout
            {
                Padding = 20,
                BackgroundColor = Colors.Blue,
                Children =
            {
                new Microsoft.Maui.Controls.Label { Text = "SalesSmartX", FontSize = 22, TextColor = Colors.White },
                new Microsoft.Maui.Controls.Label { Text = "Welcome User !", TextColor = Colors.White }
            }
            };
        }

        public void ShowLogin()
        {
            Items.Clear();

            Items.Add(new ShellContent
            {
                Route = nameof(Login),
                ContentTemplate = new DataTemplate(() => new Login(_authService))
            });
        }

        public void ShowMainMenu(string role)
        {
            Items.Clear();

            var deliveryPage = new ShellContent
            {
                Title = "Delivery Schedule",
                Route = nameof(MainDelivery),
                ContentTemplate = new DataTemplate(typeof(MainDelivery))
            };

            var salesPage = new ShellContent
            {
                Title = "Sales Main",
                Route = nameof(SalesMain),
                ContentTemplate = new DataTemplate(typeof(SalesMain))
            };

            var delivery = new FlyoutItem
            {
                Title = "Delivery",
                Icon = "delivery.png"
            };
            delivery.Items.Add(deliveryPage);

            var sales = new FlyoutItem
            {
                Title = "Sales",
                Icon = "sales.png"
            };
            sales.Items.Add(salesPage);

            var customers = new FlyoutItem
            {
                Title = "Customers",
                Icon = "user.png"
            };
            customers.Items.Add(new ShellContent
            {
                Title = "Party Challan",
                ContentTemplate = new DataTemplate(typeof(PartyChallan))
            });

            var settings = new FlyoutItem
            {
                Title = "Settings",
                Icon = "setting.png"
            };
            settings.Items.Add(new ShellContent
            {
                Title = "Settings",
                ContentTemplate = new DataTemplate(typeof(settingpage))
            });

            Items.Add(delivery);
            Items.Add(sales);
            Items.Add(customers);
            Items.Add(settings);

            // 👇 Open page based on role
            if (role == "Deliveryman")
                CurrentItem = delivery;

            else if (role == "Salesman")
                CurrentItem = sales;
        }
        private void RegisterRoutes()
        {
            Routing.RegisterRoute(nameof(PartyChallan), typeof(PartyChallan));
            Routing.RegisterRoute(nameof(ReturnChallan), typeof(ReturnChallan));
            Routing.RegisterRoute(nameof(SalesOrder), typeof(SalesOrder));
            Routing.RegisterRoute(nameof(ImagePreview), typeof(ImagePreview));
            Routing.RegisterRoute(nameof(InvoiceCameraPage), typeof(InvoiceCameraPage));
        }

        private ShellContent CreateShellContent(string route, Type pageType)
        {
            return new ShellContent
            {
                Route = route,
                ContentTemplate = new DataTemplate(pageType)
            };
        }

        private ShellContent CreateShellContent(string route, Func<Page> pageFactory)
        {
            return new ShellContent
            {
                Route = route,
                ContentTemplate = new DataTemplate(pageFactory)
            };
        }
    }
}
