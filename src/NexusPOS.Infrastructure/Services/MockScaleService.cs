using NexusPOS.Application.Interfaces;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Infrastructure.Services;

/// <summary>Simulated bagging-area scale: reports exactly what was scanned plus any simulated extra weight.</summary>
public sealed class MockScaleService : IScaleService, IScaleSimulator
{
    public decimal UnexpectedWeightGrams { get; set; }

    public decimal ReadWeightGrams(Basket basket)
    {
        ArgumentNullException.ThrowIfNull(basket);
        return basket.ExpectedWeightGrams + UnexpectedWeightGrams;
    }
}
