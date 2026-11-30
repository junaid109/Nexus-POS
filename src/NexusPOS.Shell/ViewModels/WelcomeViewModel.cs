using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels;

/// <summary>Attract screen shown between customers.</summary>
public sealed partial class WelcomeViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public WelcomeViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void Start() => _navigationService.NavigateTo<ScanViewModel>();

    [RelayCommand]
    private void ScanMemberCard() => _navigationService.NavigateTo<LoyaltyViewModel>();

    [RelayCommand]
    private void CallForHelp() => _navigationService.NavigateTo<StaffLoginViewModel>();
}
