using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>A line on the on-screen receipt.</summary>
public sealed record ReceiptLineViewModel(PricedLine Line)
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    public string Name => Line.Item.Name;

    public string QuantityText => Line.Item.Quantity > 1
        ? string.Format(Uk, "{0} × {1:C}", Line.Item.Quantity, Line.Item.UnitPrice)
        : string.Empty;

    public string TotalText => Line.Total.ToString("C", Uk);

    public bool HasPromotion => Line.PromotionLabel is not null && Line.Savings > 0;

    public string? PromotionLabel => Line.PromotionLabel;
}

/// <summary>Thank-you screen with the receipt. Returns to the welcome screen on its own after a short wait.</summary>
public sealed partial class CompleteViewModel : ObservableObject
{
    private const int AutoReturnSeconds = 30;
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    private readonly INavigationService _navigationService;
    private readonly CheckoutSession _session;
    private readonly IScaleSimulator _scaleSimulator;
    private readonly DispatcherTimer _timer;
    private int _secondsLeft = AutoReturnSeconds;

    public CompleteViewModel(INavigationService navigationService, CheckoutSession session, IScaleSimulator scaleSimulator)
    {
        _navigationService = navigationService;
        _session = session;
        _scaleSimulator = scaleSimulator;

        var receipt = session.LastReceipt
            ?? throw new InvalidOperationException("The complete screen needs a finished sale.");

        Greeting = receipt.MemberFirstName is { } name ? $"Thank you, {name}" : "Thank you";
        Lines = receipt.Lines.Select(line => new ReceiptLineViewModel(line)).ToList();
        TotalText = receipt.Total.ToString("C", Uk);
        HasSavings = receipt.Savings > 0;
        SavingsText = "-" + receipt.Savings.ToString("C", Uk);
        PaidWithText = receipt.PaymentMethod == PaymentMethod.Card
            ? receipt.CardSummary ?? "Card"
            : "Cash " + receipt.AmountTendered.ToString("C", Uk);
        HasChange = receipt.ChangeDue > 0;
        ChangeText = receipt.ChangeDue.ToString("C", Uk);
        PointsText = receipt.PointsEarned > 0 ? $"You earned {receipt.PointsEarned} points today" : null;
        ReferenceText = $"Ref {receipt.TransactionId.ToString()[..8].ToUpperInvariant()} · {receipt.CompletedAt:dd MMM yyyy HH:mm}";
        AutoReturnText = $"Returning to start in {_secondsLeft}s";

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    public string Greeting { get; }

    public IReadOnlyList<ReceiptLineViewModel> Lines { get; }

    public string TotalText { get; }

    public bool HasSavings { get; }

    public string SavingsText { get; }

    public string PaidWithText { get; }

    public bool HasChange { get; }

    public string ChangeText { get; }

    public string? PointsText { get; }

    public string ReferenceText { get; }

    [ObservableProperty]
    private string autoReturnText;

    [RelayCommand]
    private void Finish()
    {
        _timer.Stop();
        _scaleSimulator.UnexpectedWeightGrams = 0m;
        _session.Reset();
        _navigationService.NavigateTo<HomeViewModel>();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _secondsLeft--;
        AutoReturnText = $"Returning to start in {_secondsLeft}s";
        if (_secondsLeft <= 0)
        {
            Finish();
        }
    }

    /// <summary>Stops the countdown (used by screenshot capture).</summary>
    public void PauseCountdown() => _timer.Stop();
}
