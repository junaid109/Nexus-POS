using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>Colleague PIN sign-in, reached from "Help" or an unexpected-item alert.</summary>
public sealed partial class StaffLoginViewModel : ObservableObject
{
    // Development PIN. A real till verifies against the store's colleague directory.
    private const string DemoPin = "1234";
    private const int PinLength = 4;

    private readonly INavigationService _navigationService;
    private readonly CheckoutSession _session;
    private string _pin = string.Empty;

    public StaffLoginViewModel(INavigationService navigationService, CheckoutSession session)
    {
        _navigationService = navigationService;
        _session = session;
    }

    [ObservableProperty]
    private string pinDots = FormatDots(0);

    [ObservableProperty]
    private string message = string.Empty;

    public bool NeedsAssistance => _session.NeedsAssistance;

    [RelayCommand]
    private void PressKey(string? key)
    {
        Message = string.Empty;
        _pin = key switch
        {
            "back" => _pin.Length > 0 ? _pin[..^1] : _pin,
            "clear" => string.Empty,
            { Length: 1 } digit when char.IsDigit(digit[0]) && _pin.Length < PinLength => _pin + digit,
            _ => _pin,
        };
        PinDots = FormatDots(_pin.Length);

        if (_pin.Length == PinLength)
        {
            if (_pin == DemoPin)
            {
                _navigationService.NavigateTo<StaffMenuViewModel>();
                return;
            }

            Message = "That PIN wasn't recognised.";
            _pin = string.Empty;
            PinDots = FormatDots(0);
        }
    }

    /// <summary>Used by the screenshot capture to show a part-entered PIN.</summary>
    public void ShowPartialPin(int digits)
    {
        _pin = new string('0', digits);
        PinDots = FormatDots(digits);
    }

    private static string FormatDots(int entered)
        => string.Join("   ", Enumerable.Range(0, PinLength).Select(i => i < entered ? "●" : "○"));

    [RelayCommand]
    private void Cancel()
    {
        if (_session.Basket.ItemCount > 0 || _session.NeedsAssistance)
        {
            _navigationService.NavigateTo<ScanViewModel>();
        }
        else
        {
            _navigationService.NavigateTo<WelcomeViewModel>();
        }
    }
}
