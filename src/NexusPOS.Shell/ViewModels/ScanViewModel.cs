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
        private static readonly string[] DemoSkus =
        [
            "50001231001",
            "50001232002",
            "50001233003",
            "50001234004",
            "50001235005"
        ];

        private readonly Basket _basket = new();
        private readonly INavigationService _navigationService;
        private readonly IPricingService _pricingService;
        private readonly IScaleService _scaleService;
        private readonly IWeightValidationService _weightValidationService;
        private int _nextDemoSkuIndex;

        [ObservableProperty]
        private ObservableCollection<BasketItem> basketItems = new();

        [ObservableProperty]
        private decimal basketTotal;

        [ObservableProperty]
        private string weightStatusMessage = "Ready to scan.";

        [ObservableProperty]
        private string lastScannedMessage = "No items scanned yet.";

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
            _navigationService.NavigateTo<PaymentSelectionViewModel>();
        }

        [RelayCommand]
        public void AddDemoItem()
        {
            var sku = DemoSkus[_nextDemoSkuIndex];
            _nextDemoSkuIndex = (_nextDemoSkuIndex + 1) % DemoSkus.Length;

            AddItem(sku);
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
            LastScannedMessage = $"{product.Name} added";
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

            if (BasketItems.Count == 0)
            {
                LastScannedMessage = "No items scanned yet.";
                WeightStatusMessage = "Ready to scan.";
            }
        }
    }
}
