using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IScaleService
{
    decimal ReadWeightGrams(Basket basket);
}

/// <summary>Development-only controls for the simulated bagging-area scale.</summary>
public interface IScaleSimulator
{
    /// <summary>Weight on the scale that does not belong to any scanned item.</summary>
    decimal UnexpectedWeightGrams { get; set; }
}
