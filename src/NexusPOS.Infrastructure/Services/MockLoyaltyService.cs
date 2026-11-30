using NexusPOS.Application.Interfaces;

namespace NexusPOS.Infrastructure.Services;

/// <summary>Development loyalty lookup. Try 1234 or 9999; any other 4+ digit number is a new member.</summary>
public sealed class MockLoyaltyService : ILoyaltyService
{
    public async Task<LoyaltyMember?> FindMemberAsync(string cardNumber, CancellationToken cancellationToken = default)
    {
        await Task.Delay(400, cancellationToken).ConfigureAwait(false);

        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 4 || !cardNumber.All(char.IsDigit))
        {
            return null;
        }

        return cardNumber switch
        {
            "1234" => new LoyaltyMember(cardNumber, "Alex", 1_520),
            "9999" => new LoyaltyMember(cardNumber, "Sam", 42),
            _ => new LoyaltyMember(cardNumber, "Member", 0),
        };
    }
}
