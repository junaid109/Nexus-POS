using NexusPOS.Application.Interfaces;
using NexusPOS.Application.Models;
using NexusPOS.Domain.Entities;

namespace NexusPOS.Application.Services;

public sealed class WeightValidationService : IWeightValidationService
{
    private const decimal DefaultToleranceGrams = 25m;

    public WeightValidationResult Validate(Basket basket, decimal actualWeightGrams)
    {
        var expectedWeightGrams = basket.ExpectedWeightGrams;
        var differenceGrams = Math.Abs(actualWeightGrams - expectedWeightGrams);

        return new WeightValidationResult(
            differenceGrams <= DefaultToleranceGrams,
            expectedWeightGrams,
            actualWeightGrams,
            differenceGrams,
            DefaultToleranceGrams);
    }
}
