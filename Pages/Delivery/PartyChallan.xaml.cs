using SalesSmartApp.ViewModels;

namespace SalesSmartApp.Pages.Delivery;

public partial class PartyChallan : ContentPage
{
    private readonly PartyChallanViewModel _vm;

    public PartyChallan(PartyChallanViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadPartyChallanAsync();   // ✅ THIS WAS MISSING
    }
}
