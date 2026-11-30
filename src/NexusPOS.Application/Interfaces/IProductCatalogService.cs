using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IProductCatalogService
{
    Product GetProductBySku(string sku);

    /// <summary>Items without a barcode (fruit, veg, bakery) that the customer picks on screen.</summary>
    IReadOnlyList<Product> GetLooseItems();

    /// <summary>Barcoded items used by the "Simulate scan" demo control.</summary>
    IReadOnlyList<Product> GetBarcodedItems();
}
