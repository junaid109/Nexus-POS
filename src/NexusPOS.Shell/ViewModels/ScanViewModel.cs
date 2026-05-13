using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;
using NexusPOS.Shell.Interfaces;
using System.Collections.ObjectModel;

namespace NexusPOS.Shell.ViewModels
{
    public partial class ScanViewModel : ObservableObject
    {
        private readonly Basket _basket = new();
        private readonly INavigationService _navigationService;
        private readonly IPricingService _pricingService;
        private readonly IScaleService _scaleService;
        private readonly IWeightValidationService _weightValidationService;

        [ObservableProperty]
        private ObservableCollection<BasketItem> basketItems = new();

        [ObservableProperty]
        private decimal basketTotal;

        [ObservableProperty]
        private string weightStatusMessage = "Ready to scan.";

        public ScanViewModel(
            INavigationService navigationService,
            IPricingService pricingService,
            IScaleService scaleService,
            IWeightValidationService weightValidationService)
        {
            _navigationService = navigationService;
            _pricingService = pricingService;
            _scaleService = scaleService;
            _weightValidationService = weightValidationService;
        }

        [RelayCommand]
        public void Pay()
        {
            // TODO: Navigate to Payment (Phase 3)
            System.Diagnostics.Debug.WriteLine("Navigate to Payment");
        }

        [RelayCommand]
        public void VoidItem(BasketItem item)
        {
            if (_basket.RemoveItem(item.Sku))
            {
                RefreshBasket();
            }
        }

        public void AddItem(string sku)
        {
            var product = _pricingService.PriceSku(sku);
            _basket.AddItem(product);
            RefreshBasket();
        }

        private void RefreshBasket()
        {
            BasketItems = new ObservableCollection<BasketItem>(_basket.Items);
            BasketTotal = _pricingService.CalculateBasketTotal(_basket);

            var actualWeightGrams = _scaleService.ReadWeightGrams(_basket);
            var validation = _weightValidationService.Validate(_basket, actualWeightGrams);

            WeightStatusMessage = validation.IsValid
                ? "Bagging area verified."
                : $"Unexpected weight: {validation.DifferenceGrams:N0}g difference.";
        }
    }
}
