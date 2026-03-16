using Microsoft.Maui.Dispatching;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.Pages.Delivery;
using SalesSmartApp.Services;
using SalesSmartApp.SqlLiteDB.SQLiteService.Servics;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SalesSmartApp.ViewModels
{
    public class PartyChallanViewModel : BaseViewModel
    {
        private readonly ILiteServices _auth;
        private readonly IAuthService _Online;
        private readonly DataTransferPageToPage _data;

        private bool _isCurrentPartyStarted;
        private int _currentPartyIndex;

        public ObservableCollection<PrtyChln> PartyChallans { get; } = new();

        public DateOnly SelectedChallanDate { get; set; }
        public string SelectedChallanNo { get; set; } = string.Empty;

        private bool _canEndChallan;
        public bool CanEndChallan
        {
            get => _canEndChallan;
            set => SetProperty(ref _canEndChallan, value);
        }

        public ICommand PtybgnClick { get; }
        public ICommand PtyEndClick { get; }
        public ICommand ChallanEnd { get; }
        public ICommand OpenCameraCommand { get; }
        public ICommand ToggleFrameCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand OpenReturnCommand { get; }
        public ICommand CloseReturnCommand { get; }
        public ICommand SubmitReturnCommand { get; }
        public ICommand SaveBreakageCommand { get; }

        public PartyChallanViewModel(
            ILiteServices auth,
            IAuthService Online,
            DataTransferPageToPage data)
        {
            _auth = auth;
            _Online = Online;
            _data = data;

            PtybgnClick = new Command<PrtyChln>(async p => await PartyBgn_Click(p));
            PtyEndClick = new Command<PrtyChln>(async p => await PartyEnd_Click(p));
            ChallanEnd = new Command<PrtyChln>(async p => await ChallanEnd_Click(p));
            //OpenCameraCommand = new Command<CamDto>(async p => await OpenCamera(p));
            ToggleFrameCommand = new Command<PrtyChln>(async p => await OpenDetails(p));
            BackCommand = new Command(async () => await GoBack());
            OpenReturnCommand = new Command<PrtyChln>(async p => await OpenReturn(p));
            CloseReturnCommand = new Command(() => IsReturnOpen = false);
            SubmitReturnCommand = new Command(async () => await SubmitReturn());
            SaveBreakageCommand = new Command<PrtyChln>(async x => await OnSaveBreakage(x));

            _ = LoadPartyChallanAsync(); // fire & forget safely
        }

        /* ================= LOAD PARTY ================= */

        public async Task LoadPartyChallanAsync()
        {
            if (string.IsNullOrWhiteSpace(_data.ChallanNo))
                return;

            var list = await _auth.ShowPartyWiseData(_data.ChallanNo);
            if (list == null || list.Count == 0)
                return;

            PartyChallans.Clear();

            foreach (var dto in list)
            {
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
                    PtyBgn = dto.PtyBgn,
                    PtyEnd = dto.PtyEnd
                });
            }

            SelectedChallanNo = _data.ChallanNo;
            SelectedChallanDate = _data.ChallanDt.HasValue
                ? DateOnly.FromDateTime(_data.ChallanDt.Value)
                : DateOnly.FromDateTime(DateTime.Today);

            //_currentPartyIndex = 0;
            //_isCurrentPartyStarted = false;

            //UpdatePartyStates();
            // 🔥 THIS RESTORES STATE WITHOUT BLOCKING
            RestoreStateFromDatabase();
            UpdatePartyStates();
        }

        /* ================= STATE MANAGEMENT ================= */


        //private void UpdatePartyStates()
        //{
        //    // Disable all first
        //    foreach (var p in PartyChallans)
        //    {
        //        p.IsPtyBgnEnabled = false;
        //        p.IsPtyEndEnabled = false;
        //        p.IsRtnEnabled = false;
        //    }

        //    if (_currentPartyIndex < 0 || _currentPartyIndex >= PartyChallans.Count)
        //    {
        //        // All parties completed
        //        CanEndChallan = true;
        //        return;
        //    }

        //    var current = PartyChallans[_currentPartyIndex];

        //    if (!_isCurrentPartyStarted)
        //    {
        //        current.IsPtyBgnEnabled = true;
        //    }
        //    else
        //    {
        //        current.IsPtyEndEnabled = true;
        //    }

        //    CanEndChallan = false;
        //}
        private void UpdatePartyStates()
        {
            // Disable all first
            foreach (var p in PartyChallans)
            {
                p.IsPtyBgnEnabled = false;
                p.IsPtyEndEnabled = false;
                p.IsRtnEnabled = false;
            }

            if (_currentPartyIndex < 0 || _currentPartyIndex >= PartyChallans.Count)
            {
                // All completed
                CanEndChallan = true;
                return;
            }

            var current = PartyChallans[_currentPartyIndex];

            // 🔥 KEY LOGIC CHANGE HERE
            if (current.PtyBgn != null && current.PtyEnd == null)
            {
                // BOTH enabled
                current.IsPtyBgnEnabled = true;
                current.IsPtyEndEnabled = true;
                current.IsRtnEnabled = true;
            }
            else if (current.PtyBgn == null)
            {
                // Only Begin enabled
                current.IsPtyBgnEnabled = true;
            }

            CanEndChallan = false;
        }

        /* ================= PARTY BEGIN ================= */

        private async Task PartyBgn_Click(PrtyChln party)
        {
            if (party == null) return;

            _currentPartyIndex = PartyChallans.IndexOf(party);
            _isCurrentPartyStarted = true;

            await _auth.UpdatePartyBgnEnd(party.ChallanNo, "PtyBgn", party.CommanCd);

            _data.ChallanNo = party.ChallanNo;
            _data.CommonCd = party.CommanCd;

            foreach (var p in PartyChallans)
                p.IsVisible = false;

            //party.IsVisible = true;

            await OpenDetails(party);

            UpdatePartyStates();

            await Shell.Current.GoToAsync("ReturnChallan");
        }
        //private void RestoreStateFromDatabase()
        //{
        //    _currentPartyIndex = -1;
        //    _isCurrentPartyStarted = false;
        //    CanEndChallan = false;

        //    for (int i = 0; i < PartyChallans.Count; i++)
        //    {
        //        var party = PartyChallans[i];

        //        // Case 1: Started but not ended → enable End
        //        if (party.PtyBgn != null && party.PtyEnd == null)
        //        {
        //            _currentPartyIndex = i;
        //            _isCurrentPartyStarted = true;
        //            return;
        //        }

        //        // Case 2: Not started yet → enable Begin
        //        if (party.PtyBgn == null)
        //        {
        //            _currentPartyIndex = i;
        //            _isCurrentPartyStarted = false;
        //            return;
        //        }
        //    }

        //    // Case 3: All completed
        //    _currentPartyIndex = PartyChallans.Count;
        //    CanEndChallan = true;
        //}

        private void RestoreStateFromDatabase()
        {
            _currentPartyIndex = -1;
            _isCurrentPartyStarted = false;
            CanEndChallan = false;

            for (int i = 0; i < PartyChallans.Count; i++)
            {
                var party = PartyChallans[i];

                // ✅ Case 1: Started but not ended
                if (party.PtyBgn != null && party.PtyEnd == null)
                {
                    _currentPartyIndex = i;
                    _isCurrentPartyStarted = true;
                    return;
                }

                // ✅ Case 2: Not started
                if (party.PtyBgn == null)
                {
                    _currentPartyIndex = i;
                    _isCurrentPartyStarted = false;
                    return;
                }
            }

            // ✅ Case 3: All completed
            _currentPartyIndex = PartyChallans.Count;
            CanEndChallan = true;
        }

        /* ================= PARTY END ================= */

        private async Task PartyEnd_Click(PrtyChln party)
        {
            if (party == null) return;

            await _auth.UpdatePartyBgnEnd(party.ChallanNo, "PtyEnd", party.CommanCd);

            foreach (var p in PartyChallans)
                p.IsVisible = true;

            _currentPartyIndex++;
            _isCurrentPartyStarted = false;

            if (_currentPartyIndex >= PartyChallans.Count)
                CanEndChallan = true;
            else
                UpdatePartyStates();
        }

        /* ================= LOAD DETAILS (OPTIMIZED) ================= */

        private async Task OpenDetails(PrtyChln party)
        {
            if (party == null || party.IsDataLoaded)
                return;

            party.InvoiceGroups.Clear();
            party.VisibleProducts.Clear();

            var invoiceData = await _auth.GetInvoiceProductDetails(
                party.ChallanNo,
                party.CommanCd);

            if (invoiceData == null || invoiceData.Count == 0)
                return;

            var rootGroup = new PrtyChln { NodeType = "InvoiceGroup" };
            party.InvoiceGroups.Add(rootGroup);

            var invoiceLookup = new Dictionary<string, PrtyChln>();

            foreach (var dto in invoiceData)
            {
                if (string.IsNullOrWhiteSpace(dto.InvNos))
                    continue;

                var invoiceParts = dto.InvNos.Split(',');

                foreach (var rawInv in invoiceParts)
                {
                    var invoiceNo = rawInv.Split('/').Last().Trim();

                    if (!invoiceLookup.TryGetValue(invoiceNo, out var invoiceNode))
                    {
                        invoiceNode = new PrtyChln
                        {
                            NodeType = "Invoice",
                            InvoiceNo = invoiceNo
                        };

                        invoiceLookup[invoiceNo] = invoiceNode;
                        rootGroup.Children.Add(invoiceNode);
                    }

                    var productNode = new PrtyChln
                    {
                        NodeType = "Product",
                        ProductName = dto.ProductName ?? "",
                        ProdCode = dto.ProdCode ?? "",
                        CommanCd = dto.CommonCd ?? "",
                        ProdCs = dto.ProdCs ?? 0,
                        ProdBt = dto.ProdBt ?? 0
                    };

                    invoiceNode.Children.Add(productNode);
                    party.VisibleProducts.Add(productNode);
                }
            }

            party.IsDataLoaded = true;
        }

        /* ================= CHALLAN END ================= */

        private async Task ChallanEnd_Click(PrtyChln party)
        {
            if (string.IsNullOrWhiteSpace(SelectedChallanNo))
                return;

            await _auth.UpdateChallanStartEnd(SelectedChallanNo, "ChlnEnd");
            await Shell.Current.GoToAsync("MainDelivery");
        }

        /* ================= BACK ================= */

        private async Task GoBack()
        {
            await Shell.Current.GoToAsync($"//{nameof(MainDelivery)}");
        }

        /* ================= RETURN ================= */

        bool _isReturnOpen;
        public bool IsReturnOpen
        {
            get => _isReturnOpen;
            set => SetProperty(ref _isReturnOpen, value);
        }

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

        bool _canSubmitReturn;
        public bool CanSubmitReturn
        {
            get => _canSubmitReturn;
            set => SetProperty(ref _canSubmitReturn, value);
        }
        private string _elapsedTime;

        public string ElapsedTime
        {
            get => _elapsedTime;
            set
            {
                _elapsedTime = value;
                OnPropertyChanged();
            }
        }

        private async Task OpenReturn(PrtyChln party)
        {
            if (party == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirm Return",
                $"Do you want to return this '{party.TotTps}' and '{party.Accountname}' order?",
                "Yes",
                "No");

            if (!confirm) return;

            IsReturnOpen = true;
        }

        private async Task SubmitReturn()
        {
            if (string.IsNullOrWhiteSpace(SelectedRegion))
                return;

            await Application.Current.MainPage.DisplayAlert(
                "Success",
                "Return saved successfully.",
                "OK");

            IsReturnOpen = false;
        }

        /* ================= BREAKAGE ================= */

        private async Task OnSaveBreakage(PrtyChln brk)
        {
            if (brk?.Children == null || brk.Children.Count == 0)
                return;

            foreach (var product in brk.Children.Where(p => p.BreakBottle > 0))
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
        }
    }
}