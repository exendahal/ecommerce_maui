using ZXing.Net.Maui;

namespace EcommerceMAUI.Views;

public partial class ScanCameraView : ContentPage
{
    public ScanCameraView()
    {
        InitializeComponent();
        cameraView.Options = new BarcodeReaderOptions { Formats = BarcodeFormats.TwoDimensional, AutoRotate = true };
    }

    private void CameraViewBarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() => _ = CloseAsync());
    }

    private void CloseCamera(object sender, EventArgs e) => _ = CloseAsync();

    private async Task CloseAsync()
    {
        cameraView.IsDetecting = false;
        await App.NavigateAsync(n => n.PopModalAsync());
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        cameraView.Handler?.DisconnectHandler();
    }
}
