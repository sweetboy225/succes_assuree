using Microsoft.UI.Xaml;

namespace SkPay.App.Maintenance;

public sealed partial class ConsoleWindow : Window
{
    private readonly Security.BiometricsService _biometrics;
    private readonly Security.PinService _pinService;
    private bool _helloVerified;

    public ConsoleWindow()
    {
        this.InitializeComponent();
        _biometrics = App.AppHost.Services.GetRequiredService<Security.BiometricsService>();
        _pinService = App.AppHost.Services.GetRequiredService<Security.PinService>();
    }

    private async void AuthHello(object sender, RoutedEventArgs e)
    {
        _helloVerified = await _biometrics.VerifyWithWindowsHelloAsync();
        this.Title = _helloVerified ? "Maintenance (Hello OK)" : "Maintenance (Hello requis)";
    }

    private async void ValidatePin(object sender, RoutedEventArgs e)
    {
        if (!_helloVerified)
        {
            this.Title = "Maintenance (Hello requis)";
            return;
        }
        var pin = PinBox.Password;
        if (await _pinService.VerifyPinAsync(pin))
        {
            this.Title = "Maintenance (accès accordé)";
        }
        else
        {
            this.Title = "Maintenance (PIN invalide)";
        }
    }

    private void OpenLogs(object sender, RoutedEventArgs e)
    {
        if (!_helloVerified)
        {
            this.Title = "Maintenance (Hello requis)";
            return;
        }
        // TODO: open local encrypted logs directory viewer or export
    }

    private void ForceSync(object sender, RoutedEventArgs e)
    {
        if (!_helloVerified)
        {
            this.Title = "Maintenance (Hello requis)";
            return;
        }
        // TODO: trigger resend of pending logs
    }
}

