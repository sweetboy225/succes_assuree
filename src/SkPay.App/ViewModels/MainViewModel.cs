using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkPay.Core.Logging;

namespace SkPay.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IEncryptedLogger _logger;

    public MainViewModel(IEncryptedLogger logger)
    {
        _logger = logger;
    }

    [RelayCommand]
    private async Task Pay()
    {
        await _logger.LogInfoAsync("Payment started");
        await Task.Delay(500);
        await _logger.LogInfoAsync("Payment finished");
    }
}

