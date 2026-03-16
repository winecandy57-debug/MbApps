//using System;
//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Linq;
//using System.Runtime.CompilerServices;
//using System.Windows.Input;

//namespace SalesSmartApp.Models
//{
//    public class PrtyChln : INotifyPropertyChanged
//    {
//        public event PropertyChangedEventHandler? PropertyChanged;
//        void OnPropertyChanged([CallerMemberName] string? n = null)
//            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));


//        /* ================= IDENTIFIER ================= */
//        public string NodeType { get; set; } = "Party"; // Party | Invoice | Product

//        /* ================= PARTY DATA ================= */
//        public string? ChallanNo { get; set; }

//        public string? Accountname { get; set; }
//        public int? ChlnSrNo { get; set; }
//        public string? TpNos { get; set; }
//        public string? InvNos { get; set; }
//        public string? TotTps { get; set; }
//        public string? TotInvs { get; set; }
//        public DateTime? ChallanDt { get; set; }
//        public DateTime? PtyBgn { get; set; }
//        public DateTime? PtyEnd { get; set; }

//        /* ================= UI STATE ================= */
//        bool _isOpen;
//        public bool IsOpen
//        {
//            get => _isOpen;
//            set
//            {
//                if (_isOpen == value) return;
//                _isOpen = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(ChevronText));
//            }
//        }
//        private bool _isSelectInv;
//        public bool IsSelectInv
//        {
//            get => _isSelectInv;
//            set
//            {
//                if (_isSelectInv == value) return;
//                _isSelectInv = value;
//                OnPropertyChanged();
//            }
//        }

//        bool _isPtyBgnEnabled;
//        public bool IsPtyBgnEnabled
//        {
//            get => _isPtyBgnEnabled;
//            set
//            {
//                if (_isPtyBgnEnabled == value) return;

//                _isPtyBgnEnabled = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(PtyBgnColor)); // 🔥 ADD THIS
//            }
//        }


//        bool _isPtyEndEnabled;
//        public bool IsPtyEndEnabled
//        {
//            get => _isPtyEndEnabled;
//            set
//            {
//                if (_isPtyEndEnabled == value) return;

//                _isPtyEndEnabled = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(PtyEndColor)); // 🔥 ADD THIS
//            }
//        }


//        bool _isRtnEnabled;
//        public bool IsRtnEnabled
//        {
//            get => _isRtnEnabled;
//            set
//            {
//                if (_isRtnEnabled == value) return;
//                _isRtnEnabled = value;
//                OnPropertyChanged();
//            }
//        }


//        public bool IsPartyStarted => PtyBgn != null && PtyEnd == null;
//        public bool IsPartyCompleted => PtyBgn != null && PtyEnd != null;

//        public Color FrameColor =>
//           IsPartyCompleted ? Color.FromArgb("#FFEDED") :
//           IsPartyStarted ? Color.FromArgb("#FFF899") :
//           Colors.WhiteSmoke;


//        public bool CanClickPtyBgn => PtyBgn == null;
//        public bool CanClickPtyEnd => PtyBgn != null && PtyEnd == null;

//        ObservableCollection<PrtyChln> _visibleProducts
//    = new ObservableCollection<PrtyChln>();

//        public ObservableCollection<PrtyChln> VisibleProducts
//        {
//            get => _visibleProducts;
//            set
//            {
//                _visibleProducts = value;
//                OnPropertyChanged();
//            }
//        }

//        public string ChevronText => IsOpen ? "▲" : "▼";

//        public bool IsDataLoaded { get; set; }



//        /* ================= INVOICE DATA ================= */
//        public string? InvoiceNo { get; set; }

//        /* ================= PRODUCT DATA ================= */
//        public string? ProductName { get; set; }
//        public string? ProdCode { get; set; }
//        public int ProdCs { get; set; }
//        public int ProdBt { get; set; }
//        public string? BandRole { get; set; }
//        public decimal InvAmt { get; set; }
//        //public int? BreakBottle { get; set; }
//        public string? CommanCd { get; set; }
//        /* ================= CHILDREN ================= */
//        public ObservableCollection<PrtyChln> Children { get; set; }

//        public string CombinedInvoiceDisplay =>
//            string.Join(",",
//                Children
//                    .Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNo))
//                    .Select(x => x.InvoiceNo)
//                    .Distinct());

//        private int _breakBottle;
//        public int BreakBottle
//        {
//            get => _breakBottle;
//            set
//            {
//                if (_breakBottle == value) return;
//                _breakBottle = value;
//                OnPropertyChanged();
//            }
//        }

//        // Static 0–9 selection list
//        public List<int> BreakNumberList { get; } =
//            new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

//        /* ================= DISPLAY LIST (CAMERA UI) ================= */
//        public ObservableCollection<string> DisplayInvoiceList { get; set; }
//            = new ObservableCollection<string>();

//        /* ================= COMMANDS ================= */
//        public ICommand ToggleCommand { get; }

//        public PrtyChln()
//        {
//            Children = new ObservableCollection<PrtyChln>();

//            Children.CollectionChanged += (s, e) =>
//            {
//                OnPropertyChanged(nameof(CombinedInvoiceDisplay));
//            };

//            ToggleCommand = new Command(() =>
//            {
//                IsOpen = !IsOpen;
//            });
//        }

//        bool _isVisible = true;
//        public bool IsVisible
//        {
//            get => _isVisible;
//            set
//            {
//                if (_isVisible == value) return;
//                _isVisible = value;
//                OnPropertyChanged();
//            }
//        }
//        private bool _isCompleted;
//        public bool IsCompleted
//        {
//            get => _isCompleted;
//            set
//            {
//                if (_isCompleted == value)
//                    return;

//                _isCompleted = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(PtyBgnColor));
//                OnPropertyChanged(nameof(PtyEndColor));
//            }
//        }
//        public Color PtyBgnColor => IsCompleted ? Colors.Green :
//        IsPtyBgnEnabled ? Colors.LightBlue : Colors.LightGrey;

//        public Color PtyEndColor =>
//            IsCompleted ? Colors.Green :
//            IsPtyEndEnabled ? Colors.Orange : Colors.LightGrey;// ptybgn and end button 

//        // ✅ BACKWARD-COMPATIBILITY ALIAS
//        public ObservableCollection<PrtyChln> InvoiceGroups
//        {
//            get => Children;
//        }

//        /* ================= TOTALS (INVOICE LEVEL) ================= */
//        public int TotalProduct => Children.Count;
//        public int TotalCase => Children.Sum(x => x.ProdCs);
//        public int TotalBottle => Children.Sum(x => x.ProdBt);
//        public int TotalBandRole => Children.Count(x => !string.IsNullOrEmpty(x.BandRole));


//        /* ================= INVOICE DISPLAY ================= */


//        private string _cameraIcon = "camera_icon.png";
//        public string CameraIcon
//        {
//            get => _cameraIcon;
//            set
//            {
//                if (_cameraIcon == value)
//                    return;

//                _cameraIcon = value;
//                OnPropertyChanged();
//            }
//        }
//        public string? CapturedImagePath { get; set; }

//    }
//}

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SalesSmartApp.Models
{
    public class PrtyChln : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        /* ================= NUMERIC UPDOWN COMMANDS ================= */

        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }

        /* ================= IDENTIFIER ================= */

        public string NodeType { get; set; } = "Party"; // Party | Invoice | Product

        /* ================= PARTY DATA ================= */

        public string? ChallanNo { get; set; }
        public string? Accountname { get; set; }
        public int? ChlnSrNo { get; set; }
        public string? TpNos { get; set; }
        public string? InvNos { get; set; }
        public string? TotTps { get; set; }
        public string? TotInvs { get; set; }
        public DateTime? ChallanDt { get; set; }
        public DateTime? PtyBgn { get; set; }
        public DateTime? PtyEnd { get; set; }
        public string? Batch { get; set; }
        public string? Mrp { get; set; }
        /* ================= UI STATE ================= */

        bool _isOpen;
        public bool IsOpen
        {
            get => _isOpen;
            set
            {
                if (_isOpen == value) return;
                _isOpen = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ChevronText));
            }
        }

        private bool _isSelectInv;
        public bool IsSelectInv
        {
            get => _isSelectInv;
            set
            {
                if (_isSelectInv == value) return;
                _isSelectInv = value;
                OnPropertyChanged();
            }
        }

        bool _isPtyBgnEnabled;
        public bool IsPtyBgnEnabled
        {
            get => _isPtyBgnEnabled;
            set
            {
                if (_isPtyBgnEnabled == value) return;
                _isPtyBgnEnabled = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PtyBgnColor));
            }
        }

        bool _isPtyEndEnabled;
        public bool IsPtyEndEnabled
        {
            get => _isPtyEndEnabled;
            set
            {
                if (_isPtyEndEnabled == value) return;
                _isPtyEndEnabled = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PtyEndColor));
            }
        }

        bool _isRtnEnabled;
        public bool IsRtnEnabled
        {
            get => _isRtnEnabled;
            set
            {
                if (_isRtnEnabled == value) return;
                _isRtnEnabled = value;
                OnPropertyChanged();
            }
        }

        public bool IsPartyStarted => PtyBgn != null && PtyEnd == null;
        public bool IsPartyCompleted => PtyBgn != null && PtyEnd != null;

        public Color FrameColor =>
            IsPartyCompleted ? Color.FromArgb("#FFEDED") :
            IsPartyStarted ? Color.FromArgb("#FFF899") :
            Colors.WhiteSmoke;

        public bool CanClickPtyBgn => PtyBgn == null;
        public bool CanClickPtyEnd => PtyBgn != null && PtyEnd == null;

        ObservableCollection<PrtyChln> _visibleProducts = new();

        public ObservableCollection<PrtyChln> VisibleProducts
        {
            get => _visibleProducts;
            set
            {
                _visibleProducts = value;
                OnPropertyChanged();
            }
        }

        private bool _isBreakageVisible;
        public bool IsBreakageVisible
        {
            get => _isBreakageVisible;
            set
            {
                _isBreakageVisible = value;
                OnPropertyChanged();
            }
        }

        public string ChevronText => IsOpen ? "▲" : "▼";

        public bool IsDataLoaded { get; set; }

        /* ================= INVOICE DATA ================= */

        public string? InvoiceNo { get; set; }

        /* ================= PRODUCT DATA ================= */

        public string? ProductName { get; set; }
        public string? ProdCode { get; set; }
        public int ProdCs { get; set; }
        public int ProdBt { get; set; }
        public string? BandRole { get; set; }
        public decimal InvAmt { get; set; }
        public string? CommanCd { get; set; }

        /* ================= CHILDREN ================= */

        public ObservableCollection<PrtyChln> Children { get; set; }

        public string CombinedInvoiceDisplay =>
            string.Join(",",
                Children
                    .Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNo))
                    .Select(x => x.InvoiceNo)
                    .Distinct());

        /* ================= BREAKAGE INPUT ================= */

        private int _breakBottle;
        public int BreakBottle
        {
            get => _breakBottle;
            set
            {
                if (_breakBottle == value) return;
                _breakBottle = value;
                OnPropertyChanged();
            }
        }

        public List<int> BreakNumberList { get; } =
            new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        /* ================= CAMERA UI ================= */

        public ObservableCollection<string> DisplayInvoiceList { get; set; }
            = new ObservableCollection<string>();

        private string _cameraIcon = "camera_icon.png";
        public string CameraIcon
        {
            get => _cameraIcon;
            set
            {
                if (_cameraIcon == value) return;
                _cameraIcon = value;
                OnPropertyChanged();
            }
        }

        //public string? CapturedImagePath { get; set; } //Temp COmmm

        /* ================= COMMANDS ================= */

        public ICommand ToggleCommand { get; }

        /* ================= CONSTRUCTOR ================= */

        public PrtyChln()
        {
            Children = new ObservableCollection<PrtyChln>();

            Children.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(CombinedInvoiceDisplay));
            };

            ToggleCommand = new Command(() =>
            {
                IsOpen = !IsOpen;
            });

            // ✅ Numeric UpDown Commands

            IncreaseCommand = new Command(() =>
            {
                BreakBottle++;
            });

            DecreaseCommand = new Command(() =>
            {
                if (BreakBottle > 0)
                    BreakBottle--;
            });
        }

        /* ================= EXTRA UI FLAGS ================= */

        bool _isVisible = true;
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value) return;
                _isVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isCompleted;
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted == value) return;
                _isCompleted = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PtyBgnColor));
                OnPropertyChanged(nameof(PtyEndColor));
            }
        }

        public Color PtyBgnColor =>
            IsCompleted ? Colors.Green :
            IsPtyBgnEnabled ? Colors.LightBlue : Colors.LightGrey;

        public Color PtyEndColor =>
            IsCompleted ? Colors.Green :
            IsPtyEndEnabled ? Colors.Orange : Colors.LightGrey;

        public ObservableCollection<PrtyChln> InvoiceGroups => Children;

        public int TotalProduct => Children.Count;
        public int TotalCase => Children.Sum(x => x.ProdCs);
        public int TotalBottle => Children.Sum(x => x.ProdBt);
        public int TotalBandRole => Children.Count(x => !string.IsNullOrEmpty(x.BandRole));
        /// <summary>
        
        /// </summary>
        private int _currentInvoiceIndex = 0;

        public bool AllInvoicesCaptured =>
            Children.Where(x => x.NodeType == "Invoice")
                    .All(x => !string.IsNullOrEmpty(x.CapturedImagePath));
        private string? _capturedImagePath;
        public string? CapturedImagePath
        {
            get => _capturedImagePath;
            set
            {
                _capturedImagePath = value;
                OnPropertyChanged();

                // update camera icon
                CameraIcon = string.IsNullOrEmpty(value)
                    ? "camera_icon.png"
                    : "camara_icon2.png";
            }
        }

    }
}
