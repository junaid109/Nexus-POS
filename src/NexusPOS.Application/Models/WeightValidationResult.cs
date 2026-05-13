namespace NexusPOS.Application.Models;

public sealed record WeightValidationResult(
    bool IsValid,
    decimal ExpectedWeightGrams,
    decimal ActualWeightGrams,
    decimal DifferenceGrams,
    decimal ToleranceGrams);
