using SalesSmartApp.Helpers;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SalesSmartApp.ViewModels;

public enum OrderStep
{
    Basic,
    Principle,
    Type,
    Products,
    Category
}

public class SalesOrderViewModel : BaseViewModel
{
    readonly ILiteServices _auth;

    OrderStep currentStep = OrderStep.Basic;

    string selectedPrincipal;
    string selectedType;
    ProductModel selectedProduct;

    public ObservableCollection<string> LicNos { get; } = new();
    public ObservableCollection<ProductModel> Types { get; } = new();

    public ObservableCollection<ProductMaster> ProductMaster { get; } = new();
    public ObservableCollection<ProductModel> Category { get; } = new();
    public ObservableCollection<ProductModel> SectionItems { get; } = new();

    Dictionary<string, OutStandingSummary>? productSummary;
    Dictionary<string, OutStandingSummary>? typeSummary;
    Dictionary<string, OutStandingSummary>? principalSummary;
    public ObservableCollection<string> Headers { get; set; } = new();
    public ObservableCollection<List<string>> Rows { get; set; } = new();
    bool showOrderDetails = false;
    public bool ShowOrderDetails
    {
        get => showOrderDetails;
        set => SetProperty(ref showOrderDetails, value);
    }
    public ICommand SelectionCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand ToggleOrderDetailsCommand { get; }
    public SalesOrderViewModel(ILiteServices auth)
    {
        _auth = auth;

        IsVisit = true;

        SelectionCommand = new Command<ProductModel>(async x => await OnSelectionAsync(x));
        NextCommand = new Command(Next);

        ToggleOrderDetailsCommand = new Command(() =>
        {
            ShowOrderDetails = !ShowOrderDetails;
        });

    }

    // ---------------- PARTY INFO ----------------

    string partyCd;
    public string PartyCd
    {
        get => partyCd;
        set
        {
            if (SetProperty(ref partyCd, value))
            {
                _ = LoadLicensesAsync(value);
                _ = LoadPartyDetailsAsync();
            }
        }
    }

    string partyName;
    public string PartyName
    {
        get => partyName;
        set => SetProperty(ref partyName, value);
    }

    string location;
    public string Location
    {
        get => location;
        set => SetProperty(ref location, value);
    }

    decimal outstanding;
    public decimal Outstanding
    {
        get => outstanding;
        set => SetProperty(ref outstanding, value);
    }

    // ---------------- LICENSE ----------------

    string selectedLicense;
    public string SelectedLicense
    {
        get => selectedLicense;
        set => SetProperty(ref selectedLicense, value);
    }

    async Task LoadLicensesAsync(string partyCd)
    {
        var lic = await _auth.GetLicenses(partyCd);

        LicNos.Clear();

        foreach (var item in lic)
            LicNos.Add(item);

        SelectedLicense = LicNos.FirstOrDefault();
    }

    // ---------------- ORDER TYPE ----------------

    bool isVisit;
    public bool IsVisit
    {
        get => isVisit;
        set => SetProperty(ref isVisit, value);
    }

    bool isParty;
    public bool IsParty
    {
        get => isParty;
        set => SetProperty(ref isParty, value);
    }

    bool isSalesman;
    public bool IsSalesman
    {
        get => isSalesman;
        set => SetProperty(ref isSalesman, value);
    }

    bool isSupervisor;
    public bool IsSupervisor
    {
        get => isSupervisor;
        set => SetProperty(ref isSupervisor, value);
    }

    bool isTeliPhonic;
    public bool IsTeliPhonic
    {
        get => isTeliPhonic;
        set => SetProperty(ref isTeliPhonic, value);
    }

    bool isCompSm;
    public bool IsCompSm
    {
        get => isCompSm;
        set => SetProperty(ref isCompSm, value);
    }

    public string VisitPerson { get; set; }
    public string PartyPerson { get; set; }
    public string PartyPhone { get; set; }
    public string SalesmanName { get; set; }
    public string SupervisorName { get; set; }

    string teliphonePerson;
    public string TeliphonePerson
    {
        get => teliphonePerson;
        set => SetProperty(ref teliphonePerson, value);
    }

    string compSmName;
    public string CompSm
    {
        get => compSmName;
        set => SetProperty(ref compSmName, value);
    }

    // ---------------- STEP VISIBILITY ----------------

    string selectedProductName;
    public string SelectedProductName
    {
        get => selectedProductName;
        set => SetProperty(ref selectedProductName, value);
    }

    string sectionTitle;
    public string SectionTitle
    {
        get => sectionTitle;
        set => SetProperty(ref sectionTitle, value);
    }

    public bool ShowSelection =>
        currentStep == OrderStep.Principle ||
        currentStep == OrderStep.Type ||
        currentStep == OrderStep.Products;

    public bool ShowType =>
        currentStep == OrderStep.Type;



    public bool ShowBasic => currentStep == OrderStep.Basic;

    public bool ShowCategory => currentStep == OrderStep.Category;

    // ---------------- SQLITE SUMMARY ----------------

    async Task LoadOutstandingSummaryAsync()
    {
        var summaryList = await _auth.GetOutstandingSummary();

        if (summaryList == null || !summaryList.Any())
            return;

        productSummary = summaryList
            .Where(x => !string.IsNullOrEmpty(x.CommonCd))
            .GroupBy(x => x.CommonCd)
            .ToDictionary(
                g => g.Key,
                g => new OutStandingSummary
                {
                    BalanceAmt = g.Sum(x => x.BalanceAmt),
                    ProductSell = g.Sum(x => x.ProductSell),
                    LastPur = g.Max(x => x.LastPur)
                });

        typeSummary = summaryList
            .Where(x => !string.IsNullOrEmpty(x.ProductType))
            .GroupBy(x => x.ProductType.Trim())
            .ToDictionary(
                g => g.Key,
                g => new OutStandingSummary
                {
                    BalanceAmt = g.Sum(x => x.BalanceAmt),
                    ProductSell = g.Sum(x => x.ProductSell),
                    LastPur = g.Max(x => x.LastPur)
                });

        principalSummary = summaryList
            .Where(x => !string.IsNullOrEmpty(x.Principle))
            .GroupBy(x => x.Principle.Trim())
            .ToDictionary(
                g => g.Key,
                g => new OutStandingSummary
                {
                    BalanceAmt = g.Sum(x => x.BalanceAmt),
                    ProductSell = g.Sum(x => x.ProductSell),
                    LastPur = g.Max(x => x.LastPur)
                });
    }

    // ---------------- LOAD PRINCIPALS ----------------

    public async Task LoadPrincipalsAsync(string userId)
    {
        await LoadOutstandingSummaryAsync();

        var data = await _auth.Princi(Setting.UserBasicDetails.UserID);

        SectionItems.Clear();

        foreach (var item in data)
        {
            var p = principalSummary != null &&
                    principalSummary.TryGetValue(item.Trim(), out var ps) ? ps : null;

            var colors = ColorRangeHelper.GetColors(p?.LastPur);

            SectionItems.Add(new ProductModel
            {
                Name = item,
                Os = p?.BalanceAmt ?? 0,
                TotSel = p?.ProductSell ?? 0,
                LastPur = p?.LastPur,
                BackgroundColor = colors.BackgroundColor,
                TextColor = colors.TextColor
            });
        }

        SectionTitle = "Select Principle";
    }

    // ---------------- LOAD TYPES ----------------

    async Task LoadTypesAsync(string principal)
    {
        await LoadOutstandingSummaryAsync();

        var data = await _auth.GetTypes(principal);

        Types.Clear();

        var types = data
            .SelectMany(x => x.Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(x => x.Trim())
            .Distinct();

        foreach (var type in types)
        {
            var t = typeSummary != null &&
                    typeSummary.TryGetValue(type.Trim(), out var ts) ? ts : null;

            var colors = ColorRangeHelper.GetColors(t?.LastPur);

            Types.Add(new ProductModel
            {
                Name = type,
                Os = t?.BalanceAmt ?? 0,
                TotSel = t?.ProductSell ?? 0,
                LastPur = t?.LastPur,
                BackgroundColor = colors.BackgroundColor,
                TextColor = colors.TextColor
            });
        }
    }

    // ---------------- LOAD PRODUCTS ----------------

    async Task LoadProductsAsync(string type, string principal)
    {
        await LoadOutstandingSummaryAsync();

        var data = await _auth.GetProducts(type, principal);

        ProductMaster.Clear();

        foreach (var item in data)
            ProductMaster.Add(item);

        LoadProductsView();
    }

    void LoadProductsView()
    {
        SectionItems.Clear();

        foreach (var p in ProductMaster)
        {
            var pr = productSummary != null &&
                     p.ProductCode != null &&
                     productSummary.TryGetValue(p.ProductCode, out var ps)
                     ? ps : null;

            var colors = ColorRangeHelper.GetColors(pr?.LastPur);

            SectionItems.Add(new ProductModel
            {
                Name = p.ProductName,
                Qty = 0,
                Os = pr?.BalanceAmt ?? 0,
                TotSel = pr?.ProductSell ?? 0,
                LastPur = pr?.LastPur,
                BackgroundColor = colors.BackgroundColor,
                TextColor = colors.TextColor
            });
        }

        SectionTitle = "Select Product";
    }
    // ---------------- CATEGORY ----------------

    //async Task OpenCategoryAsync(ProductModel product)
    //{
    //    var data = await _auth.GetCategory(product.Name);

    //    Category.Clear();

    //    foreach (var item in data)
    //        Category.Add(new ProductModel { Name = item, Qty = 0 });

    //    UpdateStep(OrderStep.Category);
    //}
    async Task OpenCategoryAsync(string product, string principal, string type)
    {
        var data = await _auth.GetCategory(product, principal, type);

        Category.Clear();

        foreach (var item in data)
        {
            Category.Add(new ProductModel
            {
                Name = item,
                Qty = 0
            });
        }

        UpdateStep(OrderStep.Category);
    }

    // ---------------- FLOW ----------------

    void UpdateStep(OrderStep step)
    {
        currentStep = step;

        OnPropertyChanged(nameof(ShowBasic));
        OnPropertyChanged(nameof(ShowSelection));
        OnPropertyChanged(nameof(ShowCategory));
        OnPropertyChanged(nameof(ShowType));
    }

    async void Next()
    {
        if (currentStep == OrderStep.Basic)
        {
            await LoadPrincipalsAsync(PartyCd);
            UpdateStep(OrderStep.Principle);
        }
    }

    public void HandleBack()
    {
        if (currentStep == OrderStep.Category)
        {
            // Back to products
            Category.Clear();
            UpdateStep(OrderStep.Products);
        }
        else if (currentStep == OrderStep.Products)
        {
            // Clear products but keep principal + type
            SectionItems.Clear();
            ProductMaster.Clear();

            // Reload principal items only
            _ = LoadPrincipalsAsync(PartyCd);

            UpdateStep(OrderStep.Type);
        }
        else if (currentStep == OrderStep.Type)
        {
            // Remove types and show only principals
            Types.Clear();

            UpdateStep(OrderStep.Principle);
        }
        else if (currentStep == OrderStep.Principle)
        {
            UpdateStep(OrderStep.Basic);
        }
    }

    // ---------------- SELECTION ----------------

    async Task OnSelectionAsync(ProductModel item)
    {
        // PRINCIPAL CLICK
        if (currentStep == OrderStep.Principle)
        {
            selectedPrincipal = item.Name;

            await LoadTypesAsync(selectedPrincipal);

            UpdateStep(OrderStep.Type);
            return;
        }

        // PRINCIPAL CLICK AGAIN WHILE TYPES ARE VISIBLE
        if (currentStep == OrderStep.Type && SectionItems.Any(x => x.Name == item.Name))
        {
            selectedPrincipal = item.Name;

            Types.Clear();

            await LoadTypesAsync(selectedPrincipal);

            return;
        }

        // TYPE CLICK
        if (currentStep == OrderStep.Type)
        {
            selectedType = item.Name;

            await LoadProductsAsync(selectedType, selectedPrincipal);

            UpdateStep(OrderStep.Products);
            return;
        }

        // PRODUCT CLICK
        if (currentStep == OrderStep.Products)
        {
            selectedProduct = item;

            SelectedProductName = item.Name;

            //await OpenCategoryAsync(selectedProduct);
            await OpenCategoryAsync(item.Name, selectedPrincipal, selectedType);

            UpdateStep(OrderStep.Category);
        }
    }

    async Task LoadPartyDetailsAsync()
    {
        if (string.IsNullOrEmpty(PartyCd))
            return;

        var party = await _auth.GetPartyDetailsByCode(PartyCd);

        if (party == null)
            return;

        VisitPerson = party.Contact;
        PartyPerson = party.Accountname;
        PartyPhone = party.Con1Phn;
        TeliphonePerson = party.Con1Phn;
        SalesmanName = party.SalesMan;
        SupervisorName = party.Supervisor;
        CompSm = party.CompSM;

        OnPropertyChanged(nameof(VisitPerson));
        OnPropertyChanged(nameof(PartyPerson));
        OnPropertyChanged(nameof(PartyPhone));
        OnPropertyChanged(nameof(TeliphonePerson));
        OnPropertyChanged(nameof(SalesmanName));
        OnPropertyChanged(nameof(SupervisorName));
        OnPropertyChanged(nameof(CompSm));
    }


 
}