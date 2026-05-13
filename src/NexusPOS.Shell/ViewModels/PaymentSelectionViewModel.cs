using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Shell.Interfaces;

namespace NexusPOS.Shell.ViewModels
{
    public partial class PaymentSelectionViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string statusMessage = "Choose payment method";

        public PaymentSelectionViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [RelayCommand]
        public void SelectCard()
        {
            StatusMessage = "Waiting for card terminal...";
        }

        [RelayCommand]
        public void SelectCash()
        {
            StatusMessage = "Cash payment selected.";
        }

        [RelayCommand]
        public void SelectCoupon()
        {
            StatusMessage = "Scan coupon barcode.";
        }

        [RelayCommand]
        public void BackToBasket()
        {
            _navigationService.NavigateTo<ScanViewModel>();
        }
    }
}
