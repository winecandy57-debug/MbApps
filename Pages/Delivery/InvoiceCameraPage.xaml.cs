
using SalesSmartApp.Models;
using SalesSmartApp.Services;
using Microsoft.Maui.Networking;

namespace SalesSmartApp.Pages.Delivery;

public partial class InvoiceCameraPage : ContentPage
{
    private readonly DataTransferPageToPage _data;
    private readonly IAuthService _Online;

    private List<string> _invoiceList = new();
    private int _currentIndex = 0;
    private string _commonCd = "";
    private bool _isBusy = false;

    public InvoiceCameraPage()
    {
        InitializeComponent();

        _data = MauiProgram.Services.GetRequiredService<DataTransferPageToPage>();
        _Online = MauiProgram.Services.GetRequiredService<IAuthService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Split invoice list
        _invoiceList = _data.InvNos.Split(',')
                                   .Select(x => x.Trim())
                                   .Where(x => !string.IsNullOrWhiteSpace(x))
                                   .ToList();

        _commonCd = _data.CommonCd;
        _currentIndex = 0;

        HighlightInvoice();

        await StartCamera();
    }

    // ==========================
    // START CAMERA
    // ==========================
    private async Task StartCamera()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Permission", "Camera permission denied", "OK");
                return;
            }

            await Task.Delay(500); // important delay
            await MyCamera.StartCameraAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Camera Start Error", ex.Message, "OK");
        }
    }

    // ==========================
    // HIGHLIGHT CURRENT INVOICE
    // ==========================
    private void HighlightInvoice()
    {
        var formatted = new FormattedString();

        for (int i = 0; i < _invoiceList.Count; i++)
        {
            formatted.Spans.Add(new Span
            {
                Text = _invoiceList[i] + "   ",
                BackgroundColor = i == _currentIndex ? Colors.Green : Colors.Transparent,
                TextColor = Colors.White
            });
        }

        LblInvoice.FormattedText = formatted;
    }


    private async void OnCaptureClicked(object sender, EventArgs e)
    {
        if (_isBusy)
            return;

        if (_currentIndex >= _invoiceList.Count)
            return;

        try
        {
            _isBusy = true;

            var photo = await MediaPicker.Default.CapturePhotoAsync();

            if (photo == null)
            {
                await DisplayAlert("Error", "Photo capture cancelled", "OK");
                return;
            }

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                string invoiceNo = _invoiceList[_currentIndex];

                string fileName =
                    $"{_commonCd}_{invoiceNo}_{DateTime.Now:yyyyMMddHHmmss}.jpg";

                string localPath =
                    Path.Combine(FileSystem.AppDataDirectory, fileName);

                using (var stream = await photo.OpenReadAsync())
                using (var fileStream = File.Create(localPath))
                {
                    await stream.CopyToAsync(fileStream);
                }

                using var savedStream = File.OpenRead(localPath);

                await _Online.SaveImeageInFolder(
                    invoiceNo,
                    savedStream,
                    Path.GetFileNameWithoutExtension(fileName),
                    "jpg",
                    _commonCd
                );

                _currentIndex++;

                if (_currentIndex < _invoiceList.Count)
                {
                    HighlightInvoice();
                }
                else
                {
                    await DisplayAlert("Done", "All invoices captured", "OK");
                    await Shell.Current.GoToAsync(nameof(ReturnChallan));
                }
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Capture Error", ex.Message, "OK");
        }
        finally
        {
            _isBusy = false;
        }
    }
    protected override bool OnBackButtonPressed()
    {
        if (_currentIndex < _invoiceList.Count)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("Warning",
                    "Please complete all invoices first.",
                    "OK");
            });

            return true;
        }

        return base.OnBackButtonPressed();
    }
}