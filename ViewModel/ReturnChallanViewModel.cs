using SalesSmartApp.Models;
using SalesSmartApp.Pages;
using SalesSmartApp.Pages.Delivery;
using SalesSmartApp.Services;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;


namespace SalesSmartApp.ViewModels
{
    public class ReturnChallanViewModel : BaseViewModel
    {
        private readonly ILiteServices _auth;
        private readonly DataTransferPageToPage _data;
        private readonly IAuthService _Online;
        private CamDto _currentCam;
        private PrtyChln _currentItem;

        private bool _isCurrentPartyStarted;
        private int _currentPartyIndex;

        public ObservableCollection<PrtyChln> PartyChallans { get; } = new();
        //public ObservableCollection<InvoiceItemViewModel> InvoiceList { get; set; }
        public ObservableCollection<int> BreakNumberList { get; } = new ObservableCollection<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };


        public DateOnly SelectedChallanDate { get; set; }
        public string SelectedChallanNo { get; set; } = string.Empty;

        private bool _canEndChallan;
        public bool CanEndChallan
        {
            get => _canEndChallan;
            set => SetProperty(ref _canEndChallan, value);
        }

        // Commands
        public ICommand PtybgnClick { get; }
        public ICommand PtyEndClick { get; }
        public ICommand PtyRtnClick { get; }
        public ICommand OpenCameraCommand { get; }

        public ICommand OpenInvoiceCameraCommand { get; }

        public ICommand ChallanEnd { get; }
        public ICommand BackCommand { get; }
        public ICommand ToggleFrameCommand { get; }
        public ICommand ToggleInvoiceCommand { get; }
        public ICommand OpenReturnCommand { get; }
        public ICommand CloseReturnCommand { get; }
        public ICommand SubmitReturnCommand { get; }
        public ICommand SaveBreakageCommand { get; }
        public bool IsAnyPartyOpen => PartyChallans.Any(x => x.IsOpen);

        public ReturnChallanViewModel(ILiteServices auth, IAuthService Online, DataTransferPageToPage data)
        {
            _auth = auth;
            _Online = Online;
            _data = data;

            //PtybgnClick = new Command<PrtyChln>(async p => await PartyBgn_Click(p));
            PtyEndClick = new Command<PrtyChln>(async p => await PartyEnd_Click(p));
       //     PtyRtnClick = new Command<PrtyChln>(async p => await PartyRtn_Click(p));
            ChallanEnd = new Command<PrtyChln>(async p => await ChallanEnd_Click(p));
            //OpenCameraCommand = new Command<CamDto>(async p => await OpenCamera(p));
            ToggleFrameCommand = new Command<PrtyChln>(async p => await OpenDetails(p));
            BackCommand = new Command(async () => await GoBack());
            OpenReturnCommand = new Command<PrtyChln>(OpenReturn);
            CloseReturnCommand = new Command(() => IsReturnOpen = false);
            SubmitReturnCommand = new Command(SubmitReturn);
            SaveBreakageCommand = new Command<PrtyChln>(async (x) => await OnSaveBreakage(x));
            OpenCameraCommand = new Command<PrtyChln>(async invoice =>
            {
                if (invoice == null || string.IsNullOrWhiteSpace(invoice.InvoiceNo))
                    return;

                // find parent party
                var party = PartyChallans
                    .FirstOrDefault(p =>
                        p.InvoiceGroups
                         .SelectMany(g => g.Children)
                         .Contains(invoice));

                if (party == null)
                    return;

                var cam = new CamDto
                {
                    InvNo = invoice.InvoiceNo,
                    CommonCd = party.CommanCd,
                    ChallanNo = SelectedChallanNo,
                    ChallanDt = SelectedChallanDate.ToDateTime(TimeOnly.MinValue),
                    PartyName = party.Accountname
                };

                await OpenCamera(cam, invoice);
            });

            OpenInvoiceCameraCommand = new Command<PrtyChln>(async invoice =>
            {
                await CaptureInvoicesSequentially(invoice);
            });



            ToggleInvoiceCommand = new Command<PrtyChln>(invoice =>
            {
                if (invoice == null)
                    return;

                var party = PartyChallans
                    .FirstOrDefault(p => p.InvoiceGroups.Contains(invoice));

                if (party == null)
                    return;

                party.VisibleProducts.Clear();

                // 🔥 SHOW ONLY SELECTED INVOICE PRODUCTS
                foreach (var product in invoice.Children)
                {
                    party.VisibleProducts.Add(product);
                }
            });


            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await LoadPartyChallanAsync();
            });
        }
        bool _isReturnOpen;
        public bool IsReturnOpen
        {
            get => _isReturnOpen;
            set => SetProperty(ref _isReturnOpen, value);
        }

        //private bool _isBreakageVisible;
        //public bool IsBreakageVisible
        //{
        //    get => _isBreakageVisible;
        //    set
        //    {
        //        _isBreakageVisible = value;
        //        OnPropertyChanged();
        //    }
        //}

        string _returnTpNo;
        public string ReturnTpNo
        {
            get => _returnTpNo;
            set => SetProperty(ref _returnTpNo, value);
        }
        string _returnPartyName;
        public string ReturnPartyName
        {
            get => _returnPartyName;
            set => SetProperty(ref _returnPartyName, value);
        }
        string _returnInvoiceNos;
        public string ReturnInvoiceNos
        {
            get => _returnInvoiceNos;
            set => SetProperty(ref _returnInvoiceNos, value);
        }
        string _returnCommonCd;
        public string ReturnCommonCd
        {
            get => _returnCommonCd;
            set => SetProperty(ref _returnCommonCd, value);
        }
        public ObservableCollection<string> RegionList { get; } =
            new ObservableCollection<string> { "Party Close", "Wrong Order", "Road Closed", "Vehicle Breakdown" };
        string _selectedRegion;
        public string SelectedRegion
        {
            get => _selectedRegion;
            set
            {
                SetProperty(ref _selectedRegion, value);
                CanSubmitReturn = !string.IsNullOrWhiteSpace(value);
            }
        }
        public List<string> ReturnFullInvoiceNos { get; set; } = new();
        bool _canSubmitReturn;
        private HashSet<string> _savedInvoiceCache = new();

        private bool _isScrollLocked;
        public bool IsScrollLocked
        {
            get => _isScrollLocked;
            set
            {
                _isScrollLocked = value;
                OnPropertyChanged();
            }
        }
        public bool CanSubmitReturn
        {
            get => _canSubmitReturn;
            set => SetProperty(ref _canSubmitReturn, value);
        }
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync($"//{nameof(PartyChallan)}");
        }
        public async Task LoadPartyChallanAsync()
        {
            if (string.IsNullOrWhiteSpace(_data.ChallanNo))
                return;

            // 🔹 Get party/invoice list
            var list = await _auth.ShowAfterPtybgn(_data.ChallanNo, _data.CommonCd);
            if (list == null || list.Count == 0)
                return;

            // 🔹 Get all saved docs in one call for this CommonCd
            // 🔥 LOAD SAVED DOCS ONCE
            var savedDocs = await _auth.GetSavedDocsByCommonCdAsync(_data.CommonCd);

            _savedInvoiceCache = savedDocs
                .Where(x => !string.IsNullOrWhiteSpace(x.DocNo))
                .Select(x => x.DocNo.Trim())
                .ToHashSet();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                PartyChallans.Clear();

                foreach (var dto in list)
                {
                    // 🔹 Determine camera icon for this invoice
                    PartyChallans.Add(new PrtyChln
                    {
                        ChallanNo = dto.ChallanNo,
                        CommanCd = dto.CommonCd,
                        Accountname = dto.PartyName,
                        InvNos = dto.InvNos,
                        TpNos = dto.TpNos,
                        TotInvs = dto.TotInvs,
                        TotTps = dto.TotTps,
                        ChlnSrNo = dto.ChlnSrNo,
                       // Batch = dto.batch,
                        IsPtyBgnEnabled = false,
                        IsPtyEndEnabled = false,
                        IsRtnEnabled = false
                    });
                }

                SelectedChallanNo = _data.ChallanNo;
                SelectedChallanDate = _data.ChallanDt.HasValue
                    ? DateOnly.FromDateTime(_data.ChallanDt.Value)
                    : DateOnly.FromDateTime(DateTime.Today);

                IsScrollLocked = false;
                _currentPartyIndex = 0;
                _isCurrentPartyStarted = false;
                UpdatePartyStates();
            });

            // 🔹 Open first party automatically
            var firstParty = PartyChallans.FirstOrDefault();
            if (firstParty != null)
            {
                await OpenDetails(firstParty);
            }
        }


        private void UpdatePartyStates()
        {
            for (int i = 0; i < PartyChallans.Count; i++)
            {
                var p = PartyChallans[i];
                p.IsPtyBgnEnabled = false;
                p.IsPtyEndEnabled = false;
                p.IsRtnEnabled = false;

                if (i == _currentPartyIndex)
                {
                    if (!_isCurrentPartyStarted)
                        p.IsPtyBgnEnabled = true;
                    else
                    {
                        p.IsPtyEndEnabled = true;
                        p.IsRtnEnabled = true;
                    }
                }
            }
        }
        private async Task MoveToNextParty()
        {
            _isCurrentPartyStarted = false;
            _currentPartyIndex++;

            if (_currentPartyIndex >= PartyChallans.Count)
            {
                CanEndChallan = true;
            }
            else
            {
                UpdatePartyStates();   // 🔥 REQUIRED
            }
        }
       
        private async Task PartyEnd_Click(PrtyChln party)
        {
            if (party == null)
                return;

            var index = PartyChallans.IndexOf(party);

            await _auth.UpdatePartyBgnEnd(
                party.ChallanNo,
                "PtyEnd",
                party.CommanCd
            );

            MainThread.BeginInvokeOnMainThread(() =>
            {
                _currentPartyIndex = index + 1;
                _isCurrentPartyStarted = false;

                // 🔥 SHOW ALL PARTIES AGAIN
                foreach (var p in PartyChallans)
                    p.IsVisible = true;
                IsScrollLocked = true; // 🔥 LOCK SCROLL

                if (_currentPartyIndex >= PartyChallans.Count)
                {
                    CanEndChallan = true;
                }
                else
                {
                    UpdatePartyStates();
                }
            });
            await Shell.Current.GoToAsync(nameof(PartyChallan));
            await LoadPartyChallanAsync();
        }

   

        public async Task OpenCamera(CamDto cam, PrtyChln item, bool forceNew = false)
        {
            if (item == null)
                return;

            _currentCam = cam;
            _currentItem = item;

            //if (!forceNew && !string.IsNullOrEmpty(item.CapturedImagePath))
            //{
            //    await Shell.Current.GoToAsync(
            //        $"{nameof(InvoiceCameraPage)}?" +
            //        $"ImagePath={Uri.EscapeDataString(item.CapturedImagePath)}" +
            //        $"&InvNo={cam.InvNo}" +
            //        $"&CommonCd={cam.CommonCd}");

            //    return;
            //}

            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo == null)
                return;

            string fileName = $"{cam.CommonCd}_{Setting.UserBasicDetails.UserID}_{DateOnly.FromDateTime(DateTime.Now):yyyyMMdd}_{cam.InvNo}";
            var localPath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using (var stream = await photo.OpenReadAsync())
            using (var fileStream = File.Create(localPath))
            {
                await stream.CopyToAsync(fileStream);
            }

            item.CapturedImagePath = localPath;
            item.CameraIcon = "camara_icon2.png";

            using var savedStream = File.OpenRead(localPath);
            await _auth.SaveDocx(cam,item);//this photo pass on  this location 


            await _Online.SaveImeageInFolder(
                cam.InvNo,
                savedStream,
                Path.GetFileNameWithoutExtension(fileName),
                "jpg",
                cam.CommonCd
            );
        }
        public async Task CaptureNewPhotoFromPreview()
        {
            if (_currentCam != null && _currentItem != null)
            {
                await OpenCamera(_currentCam, _currentItem, true);
            }
        }
        private async Task ChallanEnd_Click(PrtyChln party)
        {
            if (string.IsNullOrWhiteSpace(SelectedChallanNo))
                return;

            await _auth.UpdateChallanStartEnd(SelectedChallanNo, "ChlnEnd");

            await LoadPartyChallanAsync();
            await Shell.Current.GoToAsync("MainDelivery");
        }

        //private async Task OpenDetails(PrtyChln party)
        //{
        //    if (party == null)
        //        return;

        //    // Toggle party frame
        //    if (party.IsOpen)
        //    {
        //        party.IsOpen = false;
        //        return;
        //    }

        //    foreach (var p in PartyChallans)
        //        p.IsOpen = false;

        //    party.IsOpen = true;

        //    // Load only once
        //    if (party.IsDataLoaded)
        //        return;

        //    party.InvoiceGroups.Clear();
        //    party.DisplayInvoiceList.Clear();

        //    /* ================= LOAD DATA ================= */
        //    var invoiceData = await _auth.GetInvoiceProductDetails(
        //        party.ChallanNo,
        //        party.CommanCd
        //    );
        //    if (invoiceData == null || invoiceData.Count == 0)
        //        return;

        //    /* ================= GROUP BY INVOICE NO ================= */
        //    var groupedInvoices = invoiceData
        //        .GroupBy(x =>
        //        {
        //            if (string.IsNullOrWhiteSpace(x.InvNos))
        //                return "Unknown";

        //            var parts = x.InvNos.Split('/');
        //            return parts[^1]; // 🔥 ONLY LAST PART (1144578)
        //        });

        //    foreach (var grp in groupedInvoices)
        //    {
        //        // Create invoice group
        //        var group = new PrtyChln
        //        {
        //            InvoiceNo = grp.Key   // <-- 1144578
        //        };

        //        // Add products under invoice
        //        foreach (var item in grp)
        //        {
        //            group.Children.Add(new PrtyChln
        //            {
        //                NodeType = "Product",
        //                InvNos = item.InvNos ?? "",   // FULL VALUE STILL HERE
        //                ProdCode = item.ProdCode ?? "",
        //                ProductName = item.ProductName ?? "",
        //                CommanCd = item.CommonCd ?? "",
        //                ProdCs = item.ProdCs ?? 0,
        //                ProdBt = item.ProdBt ?? 0,
        //                BandRole = item.BandRole,
        //                InvAmt = item.InvAmt ?? 0m
        //            });
        //        }

        //        party.InvoiceGroups.Add(group);

        //        // Display invoice numbers (camera list)
        //        if (!party.DisplayInvoiceList.Contains(group.InvoiceNo))
        //            party.DisplayInvoiceList.Add(group.InvoiceNo);
        //    }

        //    party.IsDataLoaded = true;

        //    /* ================= SHOW ALL PRODUCTS INITIALLY ================= */
        //    party.VisibleProducts.Clear();

        //    foreach (var invoice in party.InvoiceGroups)
        //    {
        //        foreach (var product in invoice.Children)
        //        {
        //            party.VisibleProducts.Add(product);
        //        }
        //    }

        //    party.InvoiceGroups.Clear();

        //    //var invoiceData = await _auth.GetInvoiceProductDetails(
        //    //    party.ChallanNo,
        //    //    party.CommanCd
        //    //);

        //    if (invoiceData == null || invoiceData.Count == 0)
        //        return;

        //    /* ================= CREATE ROOT INVOICE GROUP ================= */

        //    var rootInvoiceGroup = new PrtyChln
        //    {
        //        NodeType = "InvoiceGroup"
        //    };

        //    party.InvoiceGroups.Add(rootInvoiceGroup);

        //    /* ================= SPLIT MULTIPLE INVOICES ================= */

        //    foreach (var dto in invoiceData)
        //    {
        //        if (string.IsNullOrWhiteSpace(dto.InvNos))
        //            continue;

        //        var invoiceParts = dto.InvNos.Split(',');

        //        foreach (var rawInv in invoiceParts)
        //        {
        //            var invoiceNo = rawInv.Split('/').Last().Trim();

        //            // find or create invoice node
        //            var invoiceNode = rootInvoiceGroup.Children
        //                .FirstOrDefault(x => x.InvoiceNo == invoiceNo);

        //            if (invoiceNode == null)
        //            {
        //                invoiceNode = new PrtyChln
        //                {
        //                    NodeType = "Invoice",
        //                    InvoiceNo = invoiceNo
        //                };

        //                rootInvoiceGroup.Children.Add(invoiceNode);
        //            }

        //            // add product under invoice
        //            invoiceNode.Children.Add(new PrtyChln
        //            {
        //                NodeType = "Product",
        //                ProductName = dto.ProductName ?? "",
        //                ProdCode = dto.ProdCode ?? "",
        //                CommanCd = dto.CommonCd ?? "",
        //                ProdCs = dto.ProdCs ?? 0,
        //                ProdBt = dto.ProdBt ?? 0
        //            });
        //        }
        //    }

        //    party.IsDataLoaded = true;

        //}

        private async Task OpenDetails(PrtyChln party)
        {
            if (party == null)
                return;

            if (party.IsOpen)
            {
                party.IsOpen = false;
                return;
            }

            foreach (var p in PartyChallans)
                p.IsOpen = false;

            party.IsOpen = true;

            if (party.IsDataLoaded)
                return;

            party.InvoiceGroups.Clear();
            party.VisibleProducts.Clear();

            var invoiceData = await _auth.GetInvoiceProductDetails(
                party.ChallanNo,
                party.CommanCd
            );

            if (invoiceData == null || invoiceData.Count == 0)
                return;

            // 🔥 CREATE ROOT CONTAINER
            var rootInvoiceGroup = new PrtyChln
            {
                NodeType = "InvoiceGroup"
            };

            party.InvoiceGroups.Add(rootInvoiceGroup);

            foreach (var dto in invoiceData)
            {
                if (string.IsNullOrWhiteSpace(dto.InvNos))
                    continue;

                var invoiceParts = dto.InvNos.Split(',');

                foreach (var rawInv in invoiceParts)
                {
                    var invoiceNo = rawInv.Split('/').Last().Trim();

                    var invoiceNode = rootInvoiceGroup.Children
                        .FirstOrDefault(x => x.InvoiceNo == invoiceNo);

                    if (invoiceNode == null)
                    {
                        // ✅ YOUR REQUIRED LOGIC
                        bool hasPhoto = _savedInvoiceCache.Contains(invoiceNo);

                        invoiceNode = new PrtyChln
                        {
                            NodeType = "Invoice",
                            InvoiceNo = invoiceNo,
                            CameraIcon = hasPhoto
                                ? "camara_icon2.png"
                                : "camera_icon.png"
                        };

                        rootInvoiceGroup.Children.Add(invoiceNode);
                    }

                    // Add product under invoice
                    var productNode = new PrtyChln
                    {
                        NodeType = "Product",
                        ProductName = dto.ProductName ?? "",
                        ProdCode = dto.ProdCode ?? "",
                        CommanCd = dto.CommonCd ?? "",
                        ProdCs = dto.ProdCs ?? 0,
                        ProdBt = dto.ProdBt ?? 0,
                        Batch = dto.Batch,              // ADD
                        Mrp = dto.Mrp     // ADD
                    };

                    invoiceNode.Children.Add(productNode);
                    party.VisibleProducts.Add(productNode);
                }
            }

            party.IsDataLoaded = true;
        }
        private async void OpenReturn(PrtyChln party)
        {
            if (party == null)
                return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirm Return",
                "Do you want to return this" + party.TpNos + " and " + party.Accountname + " order?",
                "Yes",
                "No"
            );


            if (!confirm)
                return;

            ReturnPartyName = party.Accountname;
            ReturnTpNo = party.TpNos;
            ReturnCommonCd = party.CommanCd;

            // 🔥 GET ALL INVOICE NOS FROM ROOT STRUCTURE
            var root = party.InvoiceGroups.FirstOrDefault();

            if (root != null)
            {
                ReturnFullInvoiceNos = root.Children
                    .Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNo))
                    .Select(x => x.InvoiceNo)
                    .Distinct()
                    .ToList();
            }
            else
            {
                ReturnFullInvoiceNos = new List<string>();
            }

            // Show invoice numbers in UI
            ReturnInvoiceNos = string.Join(", ", ReturnFullInvoiceNos);

            SelectedRegion = null;
            CanSubmitReturn = false;

            IsReturnOpen = true;
        }

        private async void SubmitReturn()
        {
            if (string.IsNullOrWhiteSpace(ReturnTpNo) ||
                string.IsNullOrWhiteSpace(ReturnCommonCd) ||
                string.IsNullOrWhiteSpace(SelectedRegion))

                return;

            try
            {

                await _auth.SaveReturnOrder(
                    // TP No
                    SelectedChallanNo, //ChallanNo
                    ReturnCommonCd, // CommonCd
                    ReturnTpNo, //TpNos
                    SelectedRegion // Region

                );


                IsReturnOpen = false;

                await Application.Current.MainPage.DisplayAlert(
                    "Success",
                    "Return saved successfully.",
                    "OK"
                );
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.Message,
                    "OK"
                );
            }
        }

        //private async Task OnSaveBreakage(PrtyChln brk)
        //{
        //    if (brk?.Children == null || brk.Children.Count == 0)
        //        return;

        //    var breakageList = brk.Children
        //        .Where(p => p.BreakBottle.HasValue && p.BreakBottle.Value > 0)
        //        .ToList();

        //    if (!breakageList.Any())
        //    {
        //        await Shell.Current.DisplayAlert("Info", "No breakage entered.", "OK");
        //        return;
        //    }

        //    foreach (var product in breakageList)
        //    {
        //        int bottleQty = product.BreakBottle ?? 0;

        //        var breakage = new BreakageReturn
        //        {
        //            ChallanNo = SelectedChallanNo,
        //            Invno = brk.InvoiceNo,
        //            BreakBottle = bottleQty.ToString(),
        //            CommonCd = product.CommanCd,
        //            ProdCode = product.ProdCode
        //        };

        //        await _auth.SaveBrakagebtl(breakage);
        //    }

        //    await Shell.Current.DisplayAlert("Success", "Breakage Saved", "OK");
        //}
        //private async Task OnSaveBreakage(PrtyChln brk)
        //{
        //    if (brk?.Children == null || brk.Children.Count == 0)
        //        return;

        //    var breakageList = brk.Children
        //        .Where(p => p.BreakBottle > 0)
        //        .ToList();

        //    if (!breakageList.Any())
        //    {
        //        await Shell.Current.DisplayAlert("Info", "No breakage entered.", "OK");
        //        return;
        //    }

        //    foreach (var product in breakageList)
        //    {
        //        var breakage = new BreakageReturn
        //        {
        //            ChallanNo = SelectedChallanNo,
        //            Invno = brk.InvoiceNo,
        //            BreakBottle = product.BreakBottle.ToString(),
        //            CommonCd = product.CommanCd,
        //            ProdCode = product.ProdCode
        //        };

        //        await _auth.SaveBrakagebtl(breakage);
        //    }

        //    await Shell.Current.DisplayAlert("Success", "Breakage Saved", "OK");
        //}

        private async Task OnSaveBreakage(PrtyChln brk)
        {
            if (brk == null)
                return;

            // 🔹 FIRST CLICK → JUST SHOW GRID
            if (!brk.Children.Any(x => x.IsBreakageVisible))
            {
                foreach (var product in brk.Children)
                {
                    product.IsBreakageVisible = true;
                }
                 
                return;
            }

            // 🔹 SECOND CLICK → SAVE DATA
            if (brk?.Children == null || brk.Children.Count == 0)
                return;

            var breakageList = brk.Children
                .Where(p => p.BreakBottle > 0)
                .ToList();

            if (!breakageList.Any())
            {
               // await Shell.Current.DisplayAlert("Info", "No breakage entered.", "OK");

                foreach (var product in brk.Children)
                {
                    product.IsBreakageVisible = false;
                }

                return;
            }
            foreach (var product in breakageList)
            {
                var breakage = new BreakageReturn
                {
                    ChallanNo = SelectedChallanNo,
                    Invno = brk.InvoiceNo,
                    BreakBottle = product.BreakBottle.ToString(),
                    CommonCd = product.CommanCd,
                    ProdCode = product.ProdCode
                };

                await _auth.SaveBrakagebtl(breakage);
            }

            await Shell.Current.DisplayAlert("Success", "Breakage Saved", "OK");

            // 🔹 Reset Values (Optional but Recommended)
            foreach (var product in breakageList)
            {
                product.BreakBottle = 0;
            }

            // 🔹 Hide Grid After Save
            brk.IsBreakageVisible = false;
        }
        private async Task CaptureInvoicesSequentially(PrtyChln party)
        {
            if (party == null) return;

            // ✅ Step 1: Extract Invoice Numbers from party.InvNos
            var invoiceNumbers = party.InvNos
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Split('/').Last()) // take only last part
                .ToList();

            if (invoiceNumbers.Count == 0)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "No invoices found!",
                    "OK"
                );
                return;
            }

            if (invoiceNumbers.Count != 0)
            {
                // ✅ Join invoice list
                string invoiceParam = string.Join(",", invoiceNumbers);

                // ✅ Fix CommonCd null
                string commonCd = party.CommanCd ?? "";

                if (string.IsNullOrWhiteSpace(commonCd))
                {
                    await Shell.Current.DisplayAlert("Error", "CommonCd is missing!", "OK");
                    return;
                }

                _data.InvNos = invoiceParam;
                _data.CommonCd = commonCd;//here i want to send The data on throu this Class but this page has not recive InvoiceCameraPage page has null data 
                await Shell.Current.GoToAsync(nameof(InvoiceCameraPage));
                //await Shell.Current.GoToAsync(
                //    $"{nameof(InvoiceCameraPage)}?" +
                //    $"Invoices={Uri.EscapeDataString(invoiceParam)}" +
                //    $"&CommonCd={Uri.EscapeDataString(commonCd)}"
                //    );

            }

            //// ✅ Step 2: Loop invoice-by-invoice
            //foreach (var invNo in invoiceNumbers)
            //{
            //    // skip if already captured (optional check)
            //    if (_savedInvoiceCache.Contains(invNo))
            //        continue;

            //    // Show invoice number before opening camera
            //    await Application.Current.MainPage.DisplayAlert(
            //        "Capture Invoice",
            //        $"Now Capture Photo for Invoice: {invNo}",
            //        "Open Camera"
            //    );

            //      //Here Direct Open Camara and in Camra Screen show The Photo no ask any question 

            //    // ✅ Step 3: Prepare Camera DTO
            //    var cam = new CamDto
            //    {
            //        InvNo       = invNo,
            //        CommonCd     = party.CommanCd,
            //        ChallanNo   = SelectedChallanNo,
            //        PartyName   = party.Accountname
            //    };

            //    // ✅ Step 4: Open Camera
            //    var tempInvoice = new PrtyChln
            //    {
            //        InvoiceNo = invNo,
            //        CommanCd = party.CommanCd
            //    };

            //    await OpenCamera(cam, tempInvoice);

            //    // ✅ Step 5: Mark invoice as saved
            //    _savedInvoiceCache.Add(invNo);
            //}

            //// ✅ Step 6: After all invoices done
            //await Application.Current.MainPage.DisplayAlert(
            //    "Done",
            //    "All Invoice Photos Captured Successfully!",
            //    "OK"
            //);

            //// Change icon
            //party.CameraIcon = "camara_icon2.png";
        }




    }
}
