using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Services;
using NexusPOS.Infrastructure.Services;
using NexusPOS.Shell.Interfaces;
using NexusPOS.Shell.Services;
using NexusPOS.Shell.ViewModels;

namespace NexusPOS.Shell;

public partial class App : System.Windows.Application
{
    public App()
    {
        InitializeComponent();
        Services = ConfigureServices();
    }

    public static new App Current => (App)System.Windows.Application.Current;

    public ServiceProvider Services { get; }

    protected override void OnStartup(StartupEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnStartup(e);

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.DataContext = Services.GetRequiredService<MainViewModel>();

        // --capture <folder>: render every screen to PNG (used for the README) and exit.
        var captureIndex = Array.IndexOf(e.Args, "--capture");
        if (captureIndex >= 0)
        {
            var folder = captureIndex + 1 < e.Args.Length ? e.Args[captureIndex + 1] : "docs/screenshots";
            ScreenCapture.Run(mainWindow, Services, folder);
            Shutdown();
            return;
        }

        // --kiosk: start full screen with no window chrome, as on a real till.
        mainWindow.SetKioskMode(e.Args.Contains("--kiosk"));
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Services.Dispose();
        base.OnExit(e);
    }

    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Hardware and back-office adapters (simulated for development).
        services.AddSingleton<IScannerService, MockScannerService>();
        services.AddSingleton<MockScaleService>();
        services.AddSingleton<IScaleService>(sp => sp.GetRequiredService<MockScaleService>());
        services.AddSingleton<IScaleSimulator>(sp => sp.GetRequiredService<MockScaleService>());
        services.AddSingleton<IPaymentTerminal, MockPaymentTerminal>();
        services.AddSingleton<ILoyaltyService, MockLoyaltyService>();
        services.AddSingleton<IProductCatalogService, MockProductCatalogService>();

        // Application services.
        services.AddSingleton<IPricingService, PricingService>();
        services.AddSingleton<IWeightValidationService, WeightValidationService>();
        services.AddSingleton<CheckoutSession>();

        // Navigation: resolve the target view model from DI and show it in the main window.
        services.AddSingleton<INavigationService>(provider =>
            new NavigationService(
                viewModelFactory: type => (ObservableObject)provider.GetRequiredService(type),
                setCurrentViewModel: viewModel => provider.GetRequiredService<MainViewModel>().CurrentViewModel = viewModel));

        // View models. The scan screen lives for the whole session; the others start fresh each visit.
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<ScanViewModel>();
        services.AddTransient<WelcomeViewModel>();
        services.AddTransient<LoyaltyViewModel>();
        services.AddTransient<PaymentViewModel>();
        services.AddTransient<CompleteViewModel>();
        services.AddTransient<StaffLoginViewModel>();
        services.AddTransient<StaffMenuViewModel>();

        services.AddTransient<MainWindow>();

        return services.BuildServiceProvider();
    }
}
