using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Services;

public sealed class PricingService : IPricingService
{
    private readonly IProductCatalogService _productCatalogService;
    private readonly Dictionary<string, MultiBuyPromotion> _multiBuyPromotions = new()
    {
        ["50001231001"] = new MultiBuyPromotion(2, 2.60m)
    };

    public PricingService(IProductCatalogService productCatalogService)
    {
        _productCatalogService = productCatalogService;
    }

    public Product PriceSku(string sku)
    {
        return _productCatalogService.GetProductBySku(sku);
    }

    public decimal CalculateBasketTotal(Basket basket)
    {
        return basket.Items.Sum(CalculateLineTotal);
    }

    private decimal CalculateLineTotal(BasketItem item)
    {
        if (!_multiBuyPromotions.TryGetValue(item.Sku, out var promotion))
        {
            return item.LineTotal;
        }

        var promotionGroups = item.Quantity / promotion.Quantity;
        var remainder = item.Quantity % promotion.Quantity;

        return (promotionGroups * promotion.Price) + (remainder * item.UnitPrice);
    }

    private sealed record MultiBuyPromotion(int Quantity, decimal Price);
}
