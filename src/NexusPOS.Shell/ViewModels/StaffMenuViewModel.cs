using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Services;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>Colleague tools: resolve bagging-area alerts, void the basket, reset the till.</summary>
public sealed partial class StaffMenuViewModel : ObservableObject
{
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("en-GB");

    private readonly INavigationService _navigationService;
    private readonly CheckoutSession _session;
    private readonly IScaleSimulator _scaleSimulator;

    public StaffMenuViewModel(INavigationService navigationService, CheckoutSession session, IScaleSimulator scaleSimulator)
    {
        _navigationService = navigationService;
        _session = session;
        _scaleSimulator = scaleSimulator;
        Refresh();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ApproveBaggingAreaCommand))]
    private bool needsAssistance;

    [ObservableProperty]
    private string baggingDetail = string.Empty;

    [ObservableProperty]
    private string basketSummary = string.Empty;

    [ObservableProperty]
    private string memberSummary = string.Empty;

    [RelayCommand(CanExecute = nameof(NeedsAssistance))]
    private void ApproveBaggingArea()
    {
        _session.ApproveBaggingArea();
        _navigationService.NavigateTo<ScanViewModel>();
    }

    [RelayCommand]
    private void VoidBasket()
    {
        _scaleSimulator.UnexpectedWeightGrams = 0m;
        _session.VoidBasket();
        Refresh();
    }

    [RelayCommand]
    private void ResetTill()
    {
        _scaleSimulator.UnexpectedWeightGrams = 0m;
        _session.Reset();
        _navigationService.NavigateTo<WelcomeViewModel>();
    }

    [RelayCommand]
    private void ReturnToCustomer()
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

    private void Refresh()
    {
        NeedsAssistance = _session.NeedsAssistance;
        var check = _session.WeightCheck;
        BaggingDetail = check is null
            ? "No reading yet."
            : NeedsAssistance
                ? string.Format(Uk, "Expected {0:N0} g, scale reads {1:N0} g ({2:N0} g difference).", check.ExpectedWeightGrams, check.ActualWeightGrams, check.DifferenceGrams)
                : string.Format(Uk, "Weight matches the basket ({0:N0} g).", check.ExpectedWeightGrams);
        BasketSummary = string.Format(Uk, "{0} items · {1:C}", _session.Basket.ItemCount, _session.Pricing.Total);
        MemberSummary = _session.Member is { } member ? $"Member card {member.CardNumber} ({member.FirstName})" : "No member card";
    }
}
