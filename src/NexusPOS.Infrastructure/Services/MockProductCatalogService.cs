using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Infrastructure.Services;

public sealed class MockProductCatalogService : IProductCatalogService
{
    private static readonly Product[] Products =
    [
        new("50001231001", "Tesco Semi Skimmed Milk 2L", 1.55m, 2_060m),
        new("50001232002", "Warburtons Toastie White Bread", 1.40m, 800m),
        new("50001233003", "Tesco Bananas Loose", 0.18m, 120m),
        new("50001234004", "Coca-Cola Zero Sugar 2L", 2.25m, 2_100m),
        new("50001235005", "Tesco Free Range Eggs 6 Pack", 1.85m, 360m)
    ];

    public Product GetProductBySku(string sku)
    {
        return Products.FirstOrDefault(product => product.Sku == sku)
            ?? new Product(sku, $"Product {sku}", 1.99m);
    }
}
