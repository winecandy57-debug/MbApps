namespace SalesSmartApp.Pages.Delivery;

public partial class MainDelivery : ContentPage
{
    public MainDelivery(MainDeliveryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
