using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Services;

public sealed class PricingService : IPricingService
{
    private readonly IProductCatalogService _productCatalogService;
    private readonly Dictionary<string, MultiBuyPromotion> _multiBuyPromotions = new()
    {
        ["50001231001"] = new MultiBuyPromotion(2, 2.60m),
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
        return CalculateBasket(basket, memberPricing: false).Total;
    }

    public BasketPricing CalculateBasket(Basket basket, bool memberPricing)
    {
        ArgumentNullException.ThrowIfNull(basket);

        var lines = basket.Items.Select(item => PriceLine(item, memberPricing)).ToList();
        var subtotal = lines.Sum(line => line.RegularTotal);
        var total = lines.Sum(line => line.Total);

        return new BasketPricing(lines, subtotal, subtotal - total, total);
    }

    private PricedLine PriceLine(BasketItem item, bool memberPricing)
    {
        var regularTotal = item.LineTotal;
        var bestTotal = regularTotal;
        string? label = null;

        if (memberPricing && item.MemberPrice is { } memberPrice && memberPrice < item.UnitPrice)
        {
            bestTotal = memberPrice * item.Quantity;
            label = $"Member price £{memberPrice:N2}";
        }

        if (_multiBuyPromotions.TryGetValue(item.Sku, out var promotion) && item.Quantity >= promotion.Quantity)
        {
            var groups = item.Quantity / promotion.Quantity;
            var remainder = item.Quantity % promotion.Quantity;
            var multiBuyTotal = (groups * promotion.Price) + (remainder * item.UnitPrice);

            if (multiBuyTotal < bestTotal)
            {
                bestTotal = multiBuyTotal;
                label = $"{promotion.Quantity} for £{promotion.Price:N2}";
            }
        }

        return new PricedLine(item, regularTotal, bestTotal, label);
    }

    private sealed record MultiBuyPromotion(int Quantity, decimal Price);
}
