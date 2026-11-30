namespace NexusPOS.Application.Interfaces;

public sealed record LoyaltyMember(string CardNumber, string FirstName, int PointsBalance);

public interface ILoyaltyService
{
    /// <summary>Looks up a loyalty card number. Returns null when the card is not recognised.</summary>
    Task<LoyaltyMember?> FindMemberAsync(string cardNumber, CancellationToken cancellationToken = default);
}
