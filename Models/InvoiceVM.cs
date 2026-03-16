//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Runtime.CompilerServices;
//using System.Linq;

//namespace SalesSmartApp.Models
//{
//    public class InvoiceVM : INotifyPropertyChanged
//    {
//        public event PropertyChangedEventHandler? PropertyChanged;
//        void OnPropertyChanged([CallerMemberName] string? n = null)
//            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

//        public string InvoiceNo { get; set; } = "";

//        bool _isOpen;
//        public bool IsOpen
//        {
//            get => _isOpen;
//            set { _isOpen = value; OnPropertyChanged(); OnPropertyChanged(nameof(Chevron)); }
//        }

//        public string Chevron => IsOpen ? "⌃" : "⌄";

//        public ObservableCollection<InvoiceProductVM> Products { get; }
//            = new ObservableCollection<InvoiceProductVM>();

//        // === TOTALS (USED BY YOUR FOOTER UI) ===
//        public int TotalProduct => Products.Count;
//        public int TotalCase => Products.Sum(x => x.ProdCs);
//        public int TotalBottle => Products.Sum(x => x.ProdBt);
//        public int TotalBandRole => Products.Count;
//    }
//}
