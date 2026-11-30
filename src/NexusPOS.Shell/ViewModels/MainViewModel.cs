using CommunityToolkit.Mvvm.ComponentModel;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Services;

namespace NexusPOS.Shell.ViewModels;

/// <summary>The kiosk shell: hosts the current screen and routes hardware scanner input.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly CheckoutSession _session;

    [ObservableProperty]
    private ObservableObject currentViewModel;

    public MainViewModel(
        IScannerService scannerService,
        CheckoutSession session,
        HomeViewModel homeViewModel)
    {
        ArgumentNullException.ThrowIfNull(scannerService);

        _session = session;
        currentViewModel = homeViewModel;

        scannerService.BarcodeScanned += OnBarcodeScanned;
        scannerService.StartListening();
    }

    private void OnBarcodeScanned(object? sender, string barcode)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            // Scans only count on the home screen; elsewhere (payment, colleague menu) they are ignored.
            if (CurrentViewModel is HomeViewModel)
            {
                _session.Scan(barcode);
            }
        });
    }
}
