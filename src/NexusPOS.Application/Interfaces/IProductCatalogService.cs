using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IProductCatalogService
{
    Product GetProductBySku(string sku);

    /// <summary>Category names in display order.</summary>
    IReadOnlyList<string> GetCategories();

    IReadOnlyList<Product> GetProductsInCategory(string category);

    /// <summary>Case-insensitive name search across the whole catalogue.</summary>
    IReadOnlyList<Product> Search(string text);

    /// <summary>Barcoded items used by the "Scan an item" demo control.</summary>
    IReadOnlyList<Product> GetBarcodedItems();
}
