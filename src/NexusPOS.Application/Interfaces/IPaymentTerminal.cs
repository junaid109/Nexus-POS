namespace NexusPOS.Application.Interfaces;

public sealed record CardPaymentResult(bool Approved, string? AuthorisationCode, string? CardSummary, string? DeclineReason);

/// <summary>
/// The card terminal attached to the till. A real implementation wraps the provider's terminal SDK;
/// the till never sees card numbers, only the outcome.
/// </summary>
public interface IPaymentTerminal
{
    Task<CardPaymentResult> TakePaymentAsync(decimal amount, CancellationToken cancellationToken = default);
}
