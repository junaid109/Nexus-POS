using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Infrastructure.Services;

public sealed class MockScaleService : IScaleService
{
    public decimal ReadWeightGrams(Basket basket)
    {
        return basket.ExpectedWeightGrams;
    }
}
