//using System.ComponentModel;
//using System.Runtime.CompilerServices;
//using System.Windows.Input;

//namespace SalesSmartApp.Models
//{
//    public class InvoiceProductVM : INotifyPropertyChanged
//    {
//        public event PropertyChangedEventHandler? PropertyChanged;

//        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
//        {
//            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
//        }

//        /* ================= EXISTING PROPERTIES ================= */

//        public string InvNos { get; set; } = "";
//        public string ProdCode { get; set; } = "";

//        private string _productName = "";
//        public string ProductName
//        {
//            get => _productName;
//            set { _productName = value; OnPropertyChanged(); }
//        }

//        private int _prodCs;
//        public int ProdCs
//        {
//            get => _prodCs;
//            set { _prodCs = value; OnPropertyChanged(); }
//        }

//        private int _prodBt;
//        public int ProdBt
//        {
//            get => _prodBt;
//            set { _prodBt = value; OnPropertyChanged(); }
//        }

//        private string? _bandRole;
//        public string? BandRole
//        {
//            get => _bandRole;
//            set { _bandRole = value; OnPropertyChanged(); }
//        }

//        private decimal _invAmt;
//        public decimal InvAmt
//        {
//            get => _invAmt;
//            set { _invAmt = value; OnPropertyChanged(); }
//        }

//        private bool _isSelectInv;
//        public bool IsSelectInv
//        {
//            get => _isSelectInv;
//            set { _isSelectInv = value; OnPropertyChanged(); }
//        }

//        /* ================= NEW (REQUIRED FOR CHEVRON) ================= */

//        private bool _isExpanded;
//        public bool IsExpanded
//        {
//            get => _isExpanded;
//            set
//            {
//                if (_isExpanded == value) return;
//                _isExpanded = value;
//                OnPropertyChanged();
//                OnPropertyChanged(nameof(InvoiceChevron));
//            }
//        }

//        // ▲ when expanded, ▼ when collapsed
//        public string InvoiceChevron => IsExpanded ? "▲" : "▼";

//        public ICommand ToggleExpandCommand { get; }

//        public InvoiceProductVM()
//        {
//            ToggleExpandCommand = new Command(() =>
//            {
//                IsExpanded = !IsExpanded;
//            });
//        }
//    }
//}
