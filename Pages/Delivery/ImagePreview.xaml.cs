using Microsoft.Maui.Controls;
using SalesSmartApp.Models;
using SalesSmartApp.Services;

namespace SalesSmartApp.Pages.Delivery;

[QueryProperty(nameof(ImagePath), "ImagePath")]
[QueryProperty(nameof(InvNo), "InvNo")]
[QueryProperty(nameof(CommonCd), "CommonCd")]

public partial class ImagePreview : ContentPage
{
    IAuthService _online;

    public string InvNo { get; set; }
    public string CommonCd { get; set; }

    string _currentPath;

    public string ImagePath
    {
        set
        {
            _currentPath = value;

            if (!string.IsNullOrEmpty(value) && File.Exists(value))
                PreviewImage.Source = ImageSource.FromFile(value);
        }
    }

    public ImagePreview(IAuthService online)
    {
        InitializeComponent();
        _online = online;
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ReturnChallan");
    }

    private async void OnClickNewClicked(object sender, EventArgs e)
    {
        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            return;

        var photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo == null)
            return;

        var fileName = $"{CommonCd}_{Setting.UserBasicDetails.UserID}_{DateTime.Now:yyyyMMdd}_{InvNo}.jpg";


        // ✅ Use CacheDirectory (safe for camera)
        var localPath = Path.Combine(FileSystem.CacheDirectory, fileName);

        try
        {
            using var stream = await photo.OpenReadAsync();
            using var fileStream = File.OpenWrite(localPath);

            await stream.CopyToAsync(fileStream);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
            return;
        }

        PreviewImage.Source = ImageSource.FromFile(localPath);

        using var savedStream = File.OpenRead(localPath);

        await _online.SaveImeageInFolder(
            InvNo,
            savedStream,
            Path.GetFileNameWithoutExtension(fileName),
            "jpg",
            CommonCd
        );
    }


}
