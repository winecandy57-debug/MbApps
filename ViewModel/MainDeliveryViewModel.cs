using System.Collections.ObjectModel;
using System.Windows.Input;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.Services;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using SalesSmartApp.ViewModels;

namespace SalesSmartApp.Pages.Delivery;

public class MainDeliveryViewModel : BaseViewModel
{
    private readonly ILiteServices _auth;
    private readonly IAuthService _Online;
    private readonly DataTransferPageToPage _data;

    public ObservableCollection<OnlChlnMnX> AllChallans { get; } = new();
    public ObservableCollection<OnlChlnMnX> DisplayChallans { get; } = new();
    public ObservableCollection<PartyLocation> PartyLocations { get; } = new();
    public ObservableCollection<ProductRow> Products { get; } = new();

    public ObservableCollection<DateOnly> ChallanDates { get; } = new();
    public ObservableCollection<string> ChallanNumbers { get; } = new();

    private string? _selectedChallanNo;
    DateTime dateAtTen;
    public string? SelectedChallanNo
    {
        get => _selectedChallanNo;
        set
        {
            SetProperty(ref _selectedChallanNo, value);
            _ = FilterChallan();
            _ = LoadSummaryOnly(); // 🔥 ADD
        }
    }

    private DateOnly _selectedChallanDate;
    public DateOnly SelectedChallanDate
    {
        get => _selectedChallanDate;
        set => SetProperty(ref _selectedChallanDate, value);
    }

    private bool _showDiv;
    public bool ShowDiv
    {
        get => _showDiv;
        set => SetProperty(ref _showDiv, value);
    }

    private bool _isProductLoading;
    public bool IsProductLoading
    {
        get => _isProductLoading;
        set => SetProperty(ref _isProductLoading, value);
    }

    private int _srCounter = 1;

    private string _totbotls = "0";
    public string totbotls
    {
        get => _totbotls;
        set => SetProperty(ref _totbotls, value);
    }

    private string _totCases = "0";
    public string totCases
    {
        get => _totCases;
        set => SetProperty(ref _totCases, value);
    }

    private string _sTotTps = "-";
    public string sTotTps
    {
        get => _sTotTps;
        set => SetProperty(ref _sTotTps, value);
    }

    private string _eTotTps = "-";
    public string eTotTps
    {
        get => _eTotTps;
        set => SetProperty(ref _eTotTps, value);
    }


    public ICommand ToggleDivCommand { get; }
    public ICommand StartChallanCommand { get; }
    public ICommand LoadProductCommand { get; }
    public ICommand SetSerialNumberCommand { get; }

    public MainDeliveryViewModel(ILiteServices auth, IAuthService Online, DataTransferPageToPage data)
    {
        _auth = auth;
        _Online = Online;
        _data = data;

        ToggleDivCommand = new Command(async () => await ToggleDivAsync());
        StartChallanCommand = new Command(async () => await StartChallan());
        LoadProductCommand = new Command(async () => await LoadProductAsync());
        SetSerialNumberCommand = new Command<PartyLocation>(
         async (item) => await SetSerialNumberAsync(item));


        _ = LoadDataAsync();
    }

    // ---------------- HELPER ----------------

    private static int GetNextSerial(IEnumerable<int?> existingSerials)
    {
        if (existingSerials == null)
            return 1;

        var numbers = existingSerials
            .Where(x => x.HasValue && x.Value > 0)
            .Select(x => x.Value)
            .ToList();

        return numbers.Count == 0
            ? 1
            : numbers.Max() + 1;
    }

    private static string FormatSrNo(int value)
    {
        return value.ToString("D2"); // 01, 02, 10
    }


   

    // ---------------- LOAD DATA ----------------

    private async Task LoadDataAsync()
    {
        var now = DateTime.Now;
        //SelectedChallanDate = DateOnly.FromDateTime(now);

        string userId = Setting.UserBasicDetails?.UserID ?? "";
         dateAtTen = DateTime.Today.AddHours(10);

        var mainDt = new MainChallanDt
        {
            ChallanDt = dateAtTen
        };
        // 🔍 Check pending challan
        bool canProceed = await _auth.PendingChallan(dateAtTen, userId);

        if (!canProceed)
        {
            var challanJson = await _Online.SearchChallan(mainDt, userId);
        }
        
        SelectedChallanDate = DateOnly.FromDateTime(dateAtTen);
        // 🔥 Now returns SINGLE object
        var challan = await _auth.TodayChallan(dateAtTen, userId);
        if (challan == null) return;

        AllChallans.Clear();
        AllChallans.Add(challan);

        ChallanNumbers.Clear();
        if (!string.IsNullOrWhiteSpace(challan.ChallanNo))
            ChallanNumbers.Add(challan.ChallanNo);

        SelectedChallanNo = challan.ChallanNo;

 
        await LoadProductAsync();
    }


    private async Task FilterChallan()
    {
        var item = await Task.Run(() =>
            AllChallans.FirstOrDefault(x => x.ChallanNo == SelectedChallanNo)
        );

        MainThread.BeginInvokeOnMainThread(() =>
        {
            DisplayChallans.Clear();
            if (item != null)
                DisplayChallans.Add(item);
        });
    }

    // ---------------- PARTY ----------------

    private async Task ToggleDivAsync()
    {
        ShowDiv = !ShowDiv;
        if (!ShowDiv || string.IsNullOrWhiteSpace(SelectedChallanNo)) return;

        var list = await _auth.PartyLocation(
            SelectedChallanDate.ToDateTime(TimeOnly.MinValue),
            SelectedChallanNo);

        PartyLocations.Clear();

        foreach (var d in list)
        {
            PartyLocations.Add(new PartyLocation
            {
                ChlnSr = d.ChlnSrNo,
                AccountName = d.PartyName,
                Location = d.Location,
                CommonCd = d.CommonCd,
                ChallanNo = d.ChallanNo
            });
        }
    }

    // ---------------- PRODUCTS ----------------
    private async Task LoadSummaryOnly()
    {
        if (string.IsNullOrWhiteSpace(SelectedChallanNo))
            return;

        var summary = await _auth.GetChallanProductSummary(SelectedChallanNo);
        if (summary == null) return;

        totbotls = summary.TotalProdBt.ToString();
        totCases = summary.TotalProdCs.ToString();
        sTotTps = summary.FirstTpNo ?? "-";
        eTotTps = summary.LastTpNo ?? "-";
    }

    private async Task LoadProductAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedChallanNo))
            return;

        try
        {
            IsProductLoading = true;

            var list = await _auth.LoadProduct(SelectedChallanNo);
            if (list == null) return;

            Products.Clear();

            foreach (var item in list)
            {
                Products.Add(new ProductRow
                {
                    ProductName = item.ProductName ?? string.Empty,
                    CaseQty = item.ProdCs ?? 0,
                    BottleQty = item.ProdBt ?? 0
                });
            }
        }
        finally
        {
            IsProductLoading = false;
        }
    }

    // ---------------- SERIAL ----------------

    private async Task SetSerialNumberAsync(PartyLocation item)
    {
        if (item == null)
            return;

        if (string.IsNullOrWhiteSpace(item.CommonCd))
        {
            await Application.Current.MainPage.DisplayAlert(
                "Error",
                "Party Common Code missing. Please reload.",
                "OK");
            return;
        }

        // Get existing serials (int?)
        var existingSerials = await _auth.GetSerialNumbersAsync(
            SelectedChallanNo!
        );

        // Calculate next serial
        int nextSerial = GetNextSerial(existingSerials);

        // Assign locally (UI updates immediately)
        item.ChlnSr = nextSerial;

        // Save formatted serial (01, 02, 03...)
        await _auth.SetSerialWiseParty(
            SelectedChallanNo!,
            item.CommonCd,
            FormatSrNo(nextSerial)
        );
    }




    private async Task StartChallan()
    {
        _data.ChallanNo = SelectedChallanNo;
        _data.ChallanDt = dateAtTen;
        await _auth.UpdateChallanStartEnd(SelectedChallanNo, "ChlnStart"); //Update ChallanStart
        await Shell.Current.GoToAsync("PartyChallan");
        
    }

}
public class PartyLocation : BaseViewModel
{
    private int? _chlnSr;
    public int? ChlnSr
    {
        get => _chlnSr;
        set => SetProperty(ref _chlnSr, value);
    }

    private string? _accountName;
    public string? AccountName
    {
        get => _accountName;
        set => SetProperty(ref _accountName, value);
    }

    private string? _location;
    public string? Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    private string? _commonCd;
    public string? CommonCd
    {
        get => _commonCd;
        set => SetProperty(ref _commonCd, value);
    }

    private string? _challanNo;
    public string? ChallanNo
    {
        get => _challanNo;
        set => SetProperty(ref _challanNo, value);
    }
}

public class ProductRow : BaseViewModel
{
    public string ProductName { get; set; } = "";
    public int CaseQty { get; set; }
    public int BottleQty { get; set; }
}
