using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IScaleService
{
    decimal ReadWeightGrams(Basket basket);
}
