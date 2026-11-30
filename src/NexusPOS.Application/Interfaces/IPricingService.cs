using NexusPOS.Application.Models;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IPricingService
{
    Product PriceSku(string sku);

    /// <summary>Total at regular prices, with multi-buy promotions applied.</summary>
    decimal CalculateBasketTotal(Basket basket);

    /// <summary>Prices every line, applying multi-buys and, for members, member prices.</summary>
    BasketPricing CalculateBasket(Basket basket, bool memberPricing);
}
