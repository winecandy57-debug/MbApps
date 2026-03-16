namespace SalesSmartApp.Pages.Sales;

public partial class SalesMain : ContentPage
{
    public SalesMain(SalesMainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

