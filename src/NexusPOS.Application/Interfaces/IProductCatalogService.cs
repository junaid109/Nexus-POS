using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IProductCatalogService
{
    Product GetProductBySku(string sku);
}
