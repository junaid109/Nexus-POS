using NexusPOS.Application.Models;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Interfaces;

public interface IWeightValidationService
{
    WeightValidationResult Validate(Basket basket, decimal actualWeightGrams);
}
