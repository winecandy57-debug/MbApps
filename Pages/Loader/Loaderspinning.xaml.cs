using SalesSmartApp.ViewModels;

namespace SalesSmartApp.Pages.Loader;

public partial class Loaderspinning : ContentPage
{
    public Loaderspinning()
    {
        InitializeComponent();
        BindingContext = new LoaderspinningViewModel();
    }
}
