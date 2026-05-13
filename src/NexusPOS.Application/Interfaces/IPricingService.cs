using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IPricingService
{
    Product PriceSku(string sku);

    decimal CalculateBasketTotal(Basket basket);
}
