using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using SkPay.Core.Logging;

namespace SkPay.App;

public partial class App : Application
{
    public static IHost AppHost { get; private set; } = null!;

    public App()
    {
        this.InitializeComponent();

        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddSingleton<IEncryptedLogger, Services.EncryptedLogger>();
                services.AddSingleton<Services.IKeyProvider, Services.DpapiKeyProvider>();
                services.AddSingleton<Services.IHttpLogSender, Services.HttpLogSender>();
                services.AddSingleton<Security.PinService>();
                services.AddSingleton<ViewModels.MainViewModel>();
                services.AddSingleton<MainWindow>();
                services.AddSingleton<Security.BiometricsService>();
            })
            .Build();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        await AppHost.StartAsync();
        var window = AppHost.Services.GetRequiredService<MainWindow>();
        window.Activate();
        window.EnterKioskMode();
    }

    protected override async void OnSuspending(object sender, object e)
    {
        await AppHost.StopAsync();
        AppHost.Dispose();
    }
}

