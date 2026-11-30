using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Infrastructure.Services;

/// <summary>In-memory catalogue for development. A real till would sync this from the store's price service.</summary>
public sealed class MockProductCatalogService : IProductCatalogService
{
    public const string FreshFood = "Fresh Food";
    public const string Bakery = "Bakery";
    public const string Drinks = "Drinks";
    public const string Snacks = "Snacks";
    public const string Dairy = "Dairy & Eggs";
    public const string Frozen = "Frozen";
    public const string Household = "Household";
    public const string HealthBeauty = "Health & Beauty";
    public const string Other = "Other Items";

    private static readonly string[] Categories =
        [FreshFood, Bakery, Drinks, Snacks, Dairy, Frozen, Household, HealthBeauty, Other];

    private static readonly Product[] Products =
    [
        // Fresh food (loose items have no barcode and are picked on screen).
        new("20000000101", "Bananas", 0.18m, 120m, Category: FreshFood, IsLooseItem: true),
        new("20000000102", "Pink Lady Apple", 0.45m, 180m, Category: FreshFood, IsLooseItem: true),
        new("20000000103", "Lemon", 0.30m, 110m, Category: FreshFood, IsLooseItem: true),
        new("20000000104", "Avocado", 0.85m, 200m, MemberPrice: 0.65m, Category: FreshFood, IsLooseItem: true),
        new("20000000107", "Red Pepper", 0.70m, 160m, Category: FreshFood, IsLooseItem: true),
        new("20000000108", "Broccoli", 0.79m, 350m, Category: FreshFood, IsLooseItem: true),

        // Bakery.
        new("20000000105", "Butter Croissant", 0.65m, 60m, Category: Bakery, IsLooseItem: true),
        new("20000000106", "Sourdough Roll", 0.55m, 90m, Category: Bakery, IsLooseItem: true),
        new("50001232002", "Toastie White Bread 800g", 1.40m, 800m, MemberPrice: 1.10m, Category: Bakery),
        new("50001232010", "Seeded Wholemeal Loaf", 1.75m, 800m, Category: Bakery),

        // Drinks.
        new("50001234004", "Sparkling Cola Zero 2L", 2.25m, 2_100m, MemberPrice: 1.75m, Category: Drinks),
        new("50001234011", "Still Spring Water 6 x 500ml", 1.95m, 3_100m, Category: Drinks),
        new("50001234012", "Orange Juice 1L", 1.80m, 1_050m, MemberPrice: 1.50m, Category: Drinks),
        new("50001238008", "Finest Ground Coffee 227g", 4.20m, 240m, MemberPrice: 3.50m, Category: Drinks),

        // Snacks.
        new("50001240001", "Sea Salt Crisps 150g", 1.50m, 160m, MemberPrice: 1.20m, Category: Snacks),
        new("50001240002", "Milk Chocolate Bar 100g", 1.10m, 105m, Category: Snacks),
        new("50001240003", "Salted Popcorn 100g", 1.25m, 110m, Category: Snacks),

        // Dairy and eggs.
        new("50001231001", "Semi Skimmed Milk 2L", 1.55m, 2_060m, Category: Dairy),
        new("50001235005", "Free Range Eggs 6 Pack", 1.85m, 360m, Category: Dairy),
        new("50001236006", "Mature Cheddar 400g", 3.65m, 410m, MemberPrice: 3.00m, Category: Dairy),
        new("50001239009", "Greek Style Yoghurt 500g", 1.30m, 520m, Category: Dairy),

        // Frozen.
        new("50001241001", "Frozen Mixed Berries 500g", 2.50m, 520m, MemberPrice: 2.00m, Category: Frozen),
        new("50001241002", "Garden Peas 1kg", 1.20m, 1_020m, Category: Frozen),
        new("50001241003", "Vanilla Ice Cream 1L", 2.10m, 560m, Category: Frozen),

        // Household.
        new("50001242001", "Multi-Surface Spray 500ml", 1.60m, 560m, Category: Household),
        new("50001242002", "Kitchen Roll 2 Pack", 2.00m, 300m, MemberPrice: 1.60m, Category: Household),
        new("50001242003", "Washing-Up Liquid 450ml", 1.15m, 480m, Category: Household),

        // Health and beauty.
        new("50001243001", "Hand Wash 250ml", 1.25m, 290m, Category: HealthBeauty),
        new("50001243002", "Moisturising Body Lotion", 3.50m, 420m, MemberPrice: 2.80m, Category: HealthBeauty),
        new("50001243003", "Mint Toothpaste 100ml", 1.40m, 150m, Category: HealthBeauty),

        // Other.
        new("50001237007", "Penne Pasta 500g", 0.75m, 505m, Category: Other),
        new("50001244001", "Basmati Rice 1kg", 1.90m, 1_010m, Category: Other),
        new("50001244002", "AA Batteries 4 Pack", 3.20m, 110m, Category: Other),
    ];

    public Product GetProductBySku(string sku)
    {
        return Products.FirstOrDefault(product => product.Sku == sku)
            ?? new Product(sku, $"Item {sku}", 1.99m, Category: Other);
    }

    public IReadOnlyList<string> GetCategories() => Categories;

    public IReadOnlyList<Product> GetProductsInCategory(string category)
        => Products.Where(product => product.Category == category).ToList();

    public IReadOnlyList<Product> Search(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        return Products
            .Where(product => product.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public IReadOnlyList<Product> GetBarcodedItems() => Products.Where(product => !product.IsLooseItem).ToList();
}
