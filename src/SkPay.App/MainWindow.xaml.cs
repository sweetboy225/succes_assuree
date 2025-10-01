using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using SkPay.App.ViewModels;
using System;

namespace SkPay.App;

public sealed partial class MainWindow : Window
{
    public ViewModels.MainViewModel ViewModel { get; }

    public MainWindow(ViewModels.MainViewModel viewModel)
    {
        this.InitializeComponent();
        ViewModel = viewModel;
        this.ExtendsContentIntoTitleBar = true;
    }

    public void EnterKioskMode()
    {
        var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);
        appWindow.SetPresenter(AppWindowPresenterKind.FullScreen);

        // Fullscreen presenter is sufficient for kiosk when used with Assigned Access
    }

    private void OpenMaintenance(object sender, RoutedEventArgs e)
    {
        var console = new Maintenance.ConsoleWindow();
        console.Activate();
    }
}

