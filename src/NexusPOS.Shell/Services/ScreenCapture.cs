using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;
using NexusPOS.Shell.ViewModels;

namespace NexusPOS.Shell.Services;

/// <summary>
/// Walks through a scripted shop and saves each screen as a 1920x1080 PNG.
/// Run with: dotnet run --project src/NexusPOS.Shell -- --capture docs/screenshots
/// </summary>
internal static class ScreenCapture
{
    public static void Run(MainWindow window, IServiceProvider services, string folder)
    {
        Directory.CreateDirectory(folder);

        var navigation = services.GetRequiredService<INavigationService>();
        var session = services.GetRequiredService<CheckoutSession>();
        var scale = services.GetRequiredService<IScaleSimulator>();
        var main = services.GetRequiredService<MainViewModel>();

        // Show the window off-screen so WPF lays it out, without flashing it at the user.
        window.ShowInTaskbar = false;
        window.ShowActivated = false;
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -30_000;
        window.Top = 0;
        window.Width = 1920;
        window.Height = 1120;
        window.Show();

        Save(window, folder, "01-welcome");

        navigation.NavigateTo<ScanViewModel>();
        Save(window, folder, "02-scan-empty");

        session.Scan("50001231001");
        session.Scan("50001231001");
        session.Scan("50001232002");
        session.Scan("20000000104");
        session.Scan("50001234004");
        session.Scan("20000000105");
        session.AttachMember(new LoyaltyMember("1234", "Alex", 1_520));
        session.Scan("50001238008");
        Save(window, folder, "03-scan-basket");

        scale.UnexpectedWeightGrams = 450m;
        session.RefreshBaggingArea();
        navigation.NavigateTo<ScanViewModel>();
        Save(window, folder, "04-unexpected-item");

        navigation.NavigateTo<StaffLoginViewModel>();
        ((StaffLoginViewModel)main.CurrentViewModel).ShowPartialPin(2);
        Save(window, folder, "05-colleague-pin");

        navigation.NavigateTo<StaffMenuViewModel>();
        Save(window, folder, "06-colleague-menu");
        session.ApproveBaggingArea();

        navigation.NavigateTo<LoyaltyViewModel>();
        var loyalty = (LoyaltyViewModel)main.CurrentViewModel;
        foreach (var digit in "1234")
        {
            loyalty.PressKeyCommand.Execute(digit.ToString());
        }
        Save(window, folder, "07-member-card");

        navigation.NavigateTo<PaymentViewModel>();
        Save(window, folder, "08-payment");

        ((PaymentViewModel)main.CurrentViewModel).Stage = PaymentStage.CardInProgress;
        Save(window, folder, "09-card-reader");

        ((PaymentViewModel)main.CurrentViewModel).Stage = PaymentStage.Cash;
        Save(window, folder, "10-cash");

        session.CompleteSale(PaymentMethod.Card, session.Pricing.Total, "Contactless •••• 4821");
        navigation.NavigateTo<CompleteViewModel>();
        ((CompleteViewModel)main.CurrentViewModel).PauseCountdown();
        Save(window, folder, "11-thank-you");

        scale.UnexpectedWeightGrams = 0m;
        session.Reset();
        window.Close();
    }

    private static void Save(MainWindow window, string folder, string name)
    {
        // Let bindings, templates and layout settle before rendering.
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        var surface = window.ScreenSurface;
        surface.UpdateLayout();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);

        var bitmap = new RenderTargetBitmap(1920, 1080, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(surface);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        var path = Path.Combine(folder, name + ".png");
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
