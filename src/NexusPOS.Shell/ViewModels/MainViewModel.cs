using CommunityToolkit.Mvvm.ComponentModel;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>The kiosk shell: hosts the current screen and routes hardware scanner input.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly CheckoutSession _session;

    [ObservableProperty]
    private ObservableObject currentViewModel;

    public MainViewModel(
        IScannerService scannerService,
        INavigationService navigationService,
        CheckoutSession session,
        WelcomeViewModel welcomeViewModel)
    {
        ArgumentNullException.ThrowIfNull(scannerService);

        _navigationService = navigationService;
        _session = session;
        currentViewModel = welcomeViewModel;

        scannerService.BarcodeScanned += OnBarcodeScanned;
        scannerService.StartListening();
    }

    private void OnBarcodeScanned(object? sender, string barcode)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            // Scanning from the welcome screen starts the shop, like a real self-checkout.
            if (CurrentViewModel is WelcomeViewModel or ScanViewModel)
            {
                _session.Scan(barcode);
                _navigationService.NavigateTo<ScanViewModel>();
            }
        });
    }
}
