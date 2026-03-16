using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SalesSmartApp.Models;

public class ProductModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Name { get; set; }

    int qty;
    public int Qty
    {
        get => qty;
        set
        {
            if (qty != value)
            {
                qty = value;
                OnPropertyChanged();
            }
        }
    }

    public decimal Os { get; set; }

    public decimal TotSel { get; set; }

    public DateTime? LastPur { get; set; }

    public ICommand IncreaseCommand { get; }
    public ICommand DecreaseCommand { get; }

    public ProductModel()
    {
        IncreaseCommand = new Command(() =>
        {
            Qty++;
        });

        DecreaseCommand = new Command(() =>
        {
            if (Qty > 0)
                Qty--;
        });
    }
    public Color BackgroundColor { get; set; }

    public Color TextColor { get; set; }
}