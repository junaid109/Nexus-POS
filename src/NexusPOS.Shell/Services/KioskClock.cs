using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusPOS.Shell.Services;

/// <summary>Live clock for the kiosk header. Bind with {x:Static services:KioskClock.Instance}.</summary>
public sealed partial class KioskClock : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");
    private readonly DispatcherTimer _timer;

    private KioskClock()
    {
        Update();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        _timer.Tick += (_, _) => Update();
        _timer.Start();
    }

    public static KioskClock Instance { get; } = new();

    [ObservableProperty]
    private string timeText = string.Empty;

    [ObservableProperty]
    private string dateText = string.Empty;

    private void Update()
    {
        var now = DateTime.Now;
        TimeText = now.ToString("h:mm tt", Uk).ToUpperInvariant();
        DateText = now.ToString("ddd, d MMM yyyy", Uk);
    }
}
