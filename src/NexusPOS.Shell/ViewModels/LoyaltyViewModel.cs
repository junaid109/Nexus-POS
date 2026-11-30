using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>Enter or scan a loyalty card to unlock member prices.</summary>
public sealed partial class LoyaltyViewModel : ObservableObject
{
    private const int MaxDigits = 16;

    private readonly INavigationService _navigationService;
    private readonly ILoyaltyService _loyaltyService;
    private readonly CheckoutSession _session;

    public LoyaltyViewModel(INavigationService navigationService, ILoyaltyService loyaltyService, CheckoutSession session)
    {
        _navigationService = navigationService;
        _loyaltyService = loyaltyService;
        _session = session;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FindCardCommand))]
    [NotifyPropertyChangedFor(nameof(HasCardNumber))]
    private string cardNumber = string.Empty;

    [ObservableProperty]
    private string message = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FindCardCommand))]
    private bool isBusy;

    public bool HasCardNumber => CardNumber.Length > 0;

    [RelayCommand]
    private void PressKey(string? key)
    {
        Message = string.Empty;
        CardNumber = key switch
        {
            "back" => CardNumber.Length > 0 ? CardNumber[..^1] : CardNumber,
            "clear" => string.Empty,
            { Length: 1 } digit when char.IsDigit(digit[0]) && CardNumber.Length < MaxDigits => CardNumber + digit,
            _ => CardNumber,
        };
    }

    [RelayCommand(CanExecute = nameof(CanFindCard))]
    private async Task FindCardAsync()
    {
        IsBusy = true;
        Message = "Checking your card…";

        try
        {
            var member = await _loyaltyService.FindMemberAsync(CardNumber).ConfigureAwait(true);
            if (member is null)
            {
                Message = "We couldn't find that card. Please check the number and try again.";
                return;
            }

            _session.AttachMember(member);
            _navigationService.NavigateTo<ScanViewModel>();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanFindCard() => CardNumber.Length >= 4 && !IsBusy;

    [RelayCommand]
    private void Cancel()
    {
        if (_session.Basket.ItemCount > 0)
        {
            _navigationService.NavigateTo<ScanViewModel>();
        }
        else
        {
            _navigationService.NavigateTo<WelcomeViewModel>();
        }
    }
}
