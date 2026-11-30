using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using NexusPOS.Shell.ViewModels;

namespace NexusPOS.Shell.Views;

public partial class HomeView : UserControl
{
    private HomeViewModel? _viewModel;

    public HomeView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Attach(DataContext as HomeViewModel);
        Unloaded += (_, _) => Attach(null);
        Loaded += (_, _) => Attach(DataContext as HomeViewModel);
    }

    /// <summary>Hooks view-only animations (toast, total pulse) to the view model's events.</summary>
    private void Attach(HomeViewModel? viewModel)
    {
        if (_viewModel is not null)
        {
            _viewModel.ItemAdded -= OnItemAdded;
            _viewModel.TotalChanged -= OnTotalChanged;
        }

        _viewModel = viewModel;

        if (_viewModel is not null)
        {
            _viewModel.ItemAdded += OnItemAdded;
            _viewModel.TotalChanged += OnTotalChanged;
        }
    }

    private void OnItemAdded(object? sender, string name)
    {
        ToastText.Text = "Added " + name;
        ((Storyboard)Resources["ToastShow"]).Begin(this, isControllable: true);
    }

    private void OnTotalChanged(object? sender, EventArgs e)
    {
        ((Storyboard)Resources["TotalPulse"]).Begin(this, isControllable: true);
    }

    /// <summary>Shows the toast without waiting for a scan (used by screenshot capture).</summary>
    internal void ShowToast(string name) => OnItemAdded(this, name);
}
