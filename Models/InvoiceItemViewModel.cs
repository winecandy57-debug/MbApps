//using System.ComponentModel;
//using System.Windows.Input;

//public class InvoiceItemViewModel : INotifyPropertyChanged
//{
//    public string ProdCode { get; set; }
//    public int ProdCs { get; set; }
//    public int ProdBt { get; set; }
//    public int BandRole { get; set; }

//    private bool _isExpanded = false;   // 👈 IMPORTANT
//    public bool IsExpanded
//    {
//        get => _isExpanded;
//        set
//        {
//            _isExpanded = value;
//            OnPropertyChanged(nameof(IsExpanded));
//            OnPropertyChanged(nameof(InvoiceChevron));
//        }
//    }

//    // 👇 MUST RETURN A VALUE ALWAYS
//    public string InvoiceChevron => IsExpanded ? "▲" : "▼";

//    public ICommand ToggleExpandCommand { get; }

//    public InvoiceItemViewModel()
//    {
//        ToggleExpandCommand = new Command(() =>
//        {
//            IsExpanded = !IsExpanded;
//        });
//    }

//    public event PropertyChangedEventHandler PropertyChanged;
//    void OnPropertyChanged(string name) =>
//        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
//}
