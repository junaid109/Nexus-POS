using NexusPOS.Application.Interfaces;

namespace NexusPOS.Infrastructure.Services;

/// <summary>Simulated card terminal: waits as if the customer is tapping, then approves.</summary>
public sealed class MockPaymentTerminal : IPaymentTerminal
{
    public async Task<CardPaymentResult> TakePaymentAsync(decimal amount, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            return new CardPaymentResult(false, null, null, "Nothing to pay.");
        }

        await Task.Delay(TimeSpan.FromSeconds(2.5), cancellationToken).ConfigureAwait(false);

        var authCode = Random.Shared.Next(100_000, 999_999).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return new CardPaymentResult(true, authCode, "Contactless •••• 4821", null);
    }
}
