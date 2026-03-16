
using SalesSmartApp.ViewModels;

namespace SalesSmartApp.Pages.Delivery
{
    public partial class ReturnChallan : ContentPage
    {
        ReturnChallanViewModel _vm;

        public ReturnChallan(ReturnChallanViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            _vm = vm;

            //MessagingCenter.Subscribe<InvoiceCameraPage>(this, "CaptureNew", async (s) =>
            //{
            //    await _vm.CaptureNewPhotoFromPreview();
            //});
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            //MessagingCenter.Unsubscribe<InvoiceCameraPage>(this, "CaptureNew");
        }
    }
}
