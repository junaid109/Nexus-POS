using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

public enum PaymentStage
{
    Choose,
    CardInProgress,
    CardDeclined,
    Cash,
}

public sealed partial class PaymentViewModel : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    private readonly INavigationService _navigationService;
    private readonly CheckoutSession _session;
    private readonly IPaymentTerminal _terminal;
    private decimal _cashInserted;

    public PaymentViewModel(INavigationService navigationService, CheckoutSession session, IPaymentTerminal terminal)
    {
        _navigationService = navigationService;
        _session = session;
        _terminal = terminal;

        var pricing = session.Pricing;
        TotalText = pricing.Total.ToString("C", Uk);
        SubtotalText = pricing.Subtotal.ToString("C", Uk);
        HasSavings = pricing.Savings > 0;
        SavingsText = "-" + pricing.Savings.ToString("C", Uk);
        ItemCountText = string.Format(Uk, "{0} {1}", session.Basket.ItemCount, session.Basket.ItemCount == 1 ? "item" : "items");
        MemberText = session.Member is { } member ? $"{member.FirstName}, you'll earn {(int)Math.Floor(pricing.Total)} points" : null;
        UpdateCash();
    }

    public string TotalText { get; }

    public string SubtotalText { get; }

    public bool HasSavings { get; }

    public string SavingsText { get; }

    public string ItemCountText { get; }

    public string? MemberText { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsChoosing), nameof(IsCardInProgress), nameof(IsCardDeclined), nameof(IsCash))]
    private PaymentStage stage = PaymentStage.Choose;

    public bool IsChoosing => Stage == PaymentStage.Choose;

    public bool IsCardInProgress => Stage == PaymentStage.CardInProgress;

    public bool IsCardDeclined => Stage == PaymentStage.CardDeclined;

    public bool IsCash => Stage == PaymentStage.Cash;

    [ObservableProperty]
    private string declineReason = string.Empty;

    [ObservableProperty]
    private string cashInsertedText = "£0.00";

    [ObservableProperty]
    private string cashRemainingText = string.Empty;

    [RelayCommand]
    private async Task PayByCardAsync()
    {
        Stage = PaymentStage.CardInProgress;

        var result = await _terminal.TakePaymentAsync(_session.Pricing.Total).ConfigureAwait(true);
        if (!result.Approved)
        {
            DeclineReason = result.DeclineReason ?? "The card was declined.";
            Stage = PaymentStage.CardDeclined;
            return;
        }

        _session.CompleteSale(PaymentMethod.Card, _session.Pricing.Total, result.CardSummary);
        _navigationService.NavigateTo<CompleteViewModel>();
    }

    [RelayCommand]
    private void PayByCash()
    {
        _cashInserted = 0m;
        UpdateCash();
        Stage = PaymentStage.Cash;
    }

    /// <summary>Demo stand-in for the note and coin acceptor.</summary>
    [RelayCommand]
    private void InsertCash(string? amount)
    {
        if (!decimal.TryParse(amount, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            return;
        }

        _cashInserted += value;
        UpdateCash();

        if (_cashInserted >= _session.Pricing.Total)
        {
            _session.CompleteSale(PaymentMethod.Cash, _cashInserted);
            _navigationService.NavigateTo<CompleteViewModel>();
        }
    }

    [RelayCommand]
    private void ChooseAgain() => Stage = PaymentStage.Choose;

    [RelayCommand]
    private void BackToBasket() => _navigationService.NavigateTo<HomeViewModel>();

    private void UpdateCash()
    {
        CashInsertedText = _cashInserted.ToString("C", Uk);
        var remaining = Math.Max(0m, _session.Pricing.Total - _cashInserted);
        CashRemainingText = remaining.ToString("C", Uk);
    }
}
