namespace SalesSmartApp.Pages.Delivery;

public partial class CamaraViewPage : ContentView
{
	//public string InvoiceNo
	//{
	//    get => lblInvoice.Text;
	//    set => lblInvoice.Text = value;
	//}

	//public CamaraViewPage()
	//{
	//    InitializeComponent();
	//}

	//private async void OnCaptureClicked(object sender, EventArgs e)
	//{
	//    var photo = await cameraView.CapturePhotoAsync();

	//    if (photo == null)
	//        return;

	//    string fileName = $"{InvoiceNo}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
	//    string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

	//    using var stream = await photo.OpenReadAsync();
	//    using var newStream = File.OpenWrite(filePath);
	//    await stream.CopyToAsync(newStream);

	//    await Application.Current.MainPage.DisplayAlert("Success", "Photo Captured", "OK");
	//}
}
