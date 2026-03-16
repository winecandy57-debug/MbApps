using System.Windows.Input;

namespace SalesSmartApp.ViewModels;

public class LoaderspinningViewModel : BaseViewModel
{
    private bool _isBusy;

    public ICommand SubmitCommand { get; }

    public LoaderspinningViewModel()
    {
        SubmitCommand = new Command(async () => await SubmitAsync(), () => !IsBusy);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(IsNotBusy));
                ((Command)SubmitCommand).ChangeCanExecute();
            }
        }
    }

    public bool IsNotBusy => !IsBusy;

    private async Task SubmitAsync()
    {
        try
        {
            IsBusy = true;      // 🔵 SHOW LOADER

            // 🔹 Simulate API call (replace with real API)
            await Task.Delay(3000);

            await Shell.Current.DisplayAlert(
                "Success",
                "Response received successfully",
                "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;     // 🔴 HIDE LOADER AFTER RESPONSE
        }
    }
}
