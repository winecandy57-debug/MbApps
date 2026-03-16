using SalesSmartApp.ViewModels;

namespace SalesSmartApp.Pages.Sales;

[QueryProperty(nameof(PartyCd), "PartyCd")]
[QueryProperty(nameof(PartyName), "PartyName")]
[QueryProperty(nameof(Location), "Location")]
[QueryProperty(nameof(Outstanding), "Outstanding")]
public partial class SalesOrder : ContentPage
{
    SalesOrderViewModel VM => BindingContext as SalesOrderViewModel;

    public SalesOrder(SalesOrderViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    // ---------------- Query Parameters ----------------

    public string PartyCd
    {
        set
        {
            if (VM != null)
                VM.PartyCd = value;
        }
    }

    public string PartyName
    {
        set
        {
            if (VM != null)
                VM.PartyName = value;
        }
    }

    public string Location
    {
        set
        {
            if (VM != null)
                VM.Location = value;
        }
    }

    public decimal Outstanding
    {
        set
        {
            if (VM != null)
                VM.Outstanding = value;
        }
    }

    // ---------------- Device Back Button ----------------

    protected override bool OnBackButtonPressed()
    {
        if (VM != null)
        {
            VM.HandleBack();
            return true; // prevent default back
        }

        return base.OnBackButtonPressed();
    }
}