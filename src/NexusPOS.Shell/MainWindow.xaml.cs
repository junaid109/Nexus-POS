using System.Windows;
using System.Windows.Input;

namespace NexusPOS.Shell;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>The 1920x1080 screen surface, used for screenshot capture.</summary>
    public FrameworkElement ScreenSurface => Screen;

    /// <summary>Switches between a normal window and full-screen kiosk mode.</summary>
    public void SetKioskMode(bool kiosk)
    {
        WindowStyle = kiosk ? WindowStyle.None : WindowStyle.SingleBorderWindow;
        ResizeMode = kiosk ? ResizeMode.NoResize : ResizeMode.CanResize;
        WindowState = kiosk ? WindowState.Maximized : WindowState.Normal;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        // F11 toggles kiosk mode; Esc leaves it. Handy during development.
        if (e.Key == Key.F11)
        {
            SetKioskMode(WindowStyle != WindowStyle.None);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && WindowStyle == WindowStyle.None)
        {
            SetKioskMode(false);
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }
}
