using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Infrastructure.Services;

/// <summary>In-memory catalogue for development. A real till would sync this from the store's price service.</summary>
public sealed class MockProductCatalogService : IProductCatalogService
{
    private static readonly Product[] Barcoded =
    [
        new("50001231001", "Nexus Semi Skimmed Milk 2L", 1.55m, 2_060m, Category: "Dairy"),
        new("50001232002", "Nexus Toastie White Bread 800g", 1.40m, 800m, MemberPrice: 1.10m, Category: "Bakery"),
        new("50001234004", "Sparkling Cola Zero 2L", 2.25m, 2_100m, MemberPrice: 1.75m, Category: "Drinks"),
        new("50001235005", "Nexus Free Range Eggs 6 Pack", 1.85m, 360m, Category: "Dairy"),
        new("50001236006", "Nexus Mature Cheddar 400g", 3.65m, 410m, MemberPrice: 3.00m, Category: "Dairy"),
        new("50001237007", "Nexus Penne Pasta 500g", 0.75m, 505m, Category: "Cupboard"),
        new("50001238008", "Finest Ground Coffee 227g", 4.20m, 240m, MemberPrice: 3.50m, Category: "Cupboard"),
        new("50001239009", "Nexus Greek Style Yoghurt 500g", 1.30m, 520m, Category: "Dairy"),
    ];

    private static readonly Product[] Loose =
    [
        new("20000000101", "Bananas Loose", 0.18m, 120m, Category: "Fruit", IsLooseItem: true),
        new("20000000102", "Pink Lady Apple", 0.45m, 180m, Category: "Fruit", IsLooseItem: true),
        new("20000000103", "Lemon", 0.30m, 110m, Category: "Fruit", IsLooseItem: true),
        new("20000000104", "Avocado", 0.85m, 200m, MemberPrice: 0.65m, Category: "Fruit", IsLooseItem: true),
        new("20000000105", "Butter Croissant", 0.65m, 60m, Category: "Bakery", IsLooseItem: true),
        new("20000000106", "Sourdough Roll", 0.55m, 90m, Category: "Bakery", IsLooseItem: true),
        new("20000000107", "Red Pepper", 0.70m, 160m, Category: "Vegetables", IsLooseItem: true),
        new("20000000108", "Broccoli", 0.79m, 350m, Category: "Vegetables", IsLooseItem: true),
    ];

    public Product GetProductBySku(string sku)
    {
        return Barcoded.Concat(Loose).FirstOrDefault(product => product.Sku == sku)
            ?? new Product(sku, $"Item {sku}", 1.99m);
    }

    public IReadOnlyList<Product> GetLooseItems() => Loose;

    public IReadOnlyList<Product> GetBarcodedItems() => Barcoded;
}
