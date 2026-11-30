using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NexusPOS.Shell.ViewModels;

namespace NexusPOS.Shell;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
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

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is INotifyPropertyChanged oldViewModel)
        {
            oldViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        }

        if (e.NewValue is INotifyPropertyChanged newViewModel)
        {
            newViewModel.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.CurrentViewModel))
        {
            PlayScreenTransition();
        }
    }

    /// <summary>New screens fade in and rise slightly.</summary>
    private void PlayScreenTransition()
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        Screen.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260)) { EasingFunction = ease });

        if (Screen.RenderTransform is TranslateTransform slide)
        {
            slide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, TimeSpan.FromMilliseconds(320)) { EasingFunction = ease });
        }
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
