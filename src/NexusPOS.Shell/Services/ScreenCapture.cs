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
        var home = services.GetRequiredService<HomeViewModel>();

        // Show the window off-screen so WPF lays it out and runs animations, without flashing it at the user.
        window.ShowInTaskbar = false;
        window.ShowActivated = false;
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -30_000;
        window.Top = 0;
        window.Width = 1920;
        window.Height = 1120;
        window.Show();

        Save(window, folder, "01-home");

        foreach (var sku in new[] { "20000000102", "50001231001", "50001231001", "20000000105", "50001234004" })
        {
            session.Scan(sku);
        }

        session.AttachMember(new LoyaltyMember("1234", "Alex", 1_520));
        session.Scan("50001238008");
        Save(window, folder, "02-basket", settleMs: 700);

        home.OpenCategoryCommand.Execute(home.Categories[0]);
        Save(window, folder, "03-category");

        home.SearchForItemCommand.Execute(null);
        foreach (var letter in "MILK")
        {
            home.PressSearchKeyCommand.Execute(letter.ToString());
        }
        Save(window, folder, "04-search");
        home.BrowseCategoriesCommand.Execute(null);

        scale.UnexpectedWeightGrams = 450m;
        session.RefreshBaggingArea();
        Save(window, folder, "05-unexpected-item");

        navigation.NavigateTo<StaffLoginViewModel>().ShowPartialPin(2);
        Save(window, folder, "06-colleague-pin");

        navigation.NavigateTo<StaffMenuViewModel>();
        Save(window, folder, "07-colleague-menu");
        session.ApproveBaggingArea();

        var loyalty = navigation.NavigateTo<LoyaltyViewModel>();
        foreach (var digit in "1234")
        {
            loyalty.PressKeyCommand.Execute(digit.ToString());
        }
        Save(window, folder, "08-loyalty-card");

        var payment = navigation.NavigateTo<PaymentViewModel>();
        Save(window, folder, "09-payment");

        payment.Stage = PaymentStage.CardInProgress;
        Save(window, folder, "10-card-reader");

        payment.Stage = PaymentStage.Cash;
        Save(window, folder, "11-cash");

        session.CompleteSale(PaymentMethod.Card, session.Pricing.Total, "Contactless •••• 4821");
        navigation.NavigateTo<CompleteViewModel>().PauseCountdown();
        Save(window, folder, "12-thank-you", settleMs: 1200);

        scale.UnexpectedWeightGrams = 0m;
        session.Reset();
        window.Close();
    }

    private static void Save(MainWindow window, string folder, string name, int settleMs = 900)
    {
        // Let bindings, layout and entrance animations finish before rendering.
        Wait(window.Dispatcher, settleMs);
        var surface = window.ScreenSurface;
        surface.UpdateLayout();

        var bitmap = new RenderTargetBitmap(1920, 1080, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(surface);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        var path = Path.Combine(folder, name + ".png");
        using var stream = File.Create(path);
        encoder.Save(stream);
    }

    /// <summary>Keeps the dispatcher (and so rendering and animations) running for a while.</summary>
    private static void Wait(Dispatcher dispatcher, int milliseconds)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(milliseconds), DispatcherPriority.Normal, (sender, _) =>
        {
            ((DispatcherTimer)sender!).Stop();
            frame.Continue = false;
        }, dispatcher);
        timer.Start();
        Dispatcher.PushFrame(frame);
    }
}
