namespace MiniBank.Accounts.Domain;

public enum CustomerSegment
{
    Particulier,
    Professionnel
}

public sealed class Customer
{
    public required string Id { get; init; }
    public required string FullName { get; init; }
    public CustomerSegment Segment { get; init; }
    public required string City { get; init; }
}

/// <summary>
/// Compte bancaire. Le solde ne change que par un débit ou un crédit, chacun accompagné d'un mouvement.
/// </summary>
public sealed class Account
{
    public required string Id { get; init; }
    public required string CustomerId { get; init; }
    public required string Iban { get; init; }
    public required string Currency { get; init; }
    public decimal Balance { get; set; }
    public DateOnly OpenedOn { get; init; }
}

public sealed class Movement
{
    public long Id { get; init; }
    public required string AccountId { get; init; }
    public DateTimeOffset BookedAt { get; init; }
    public required string Label { get; init; }
    public decimal Amount { get; init; }
    public required string Reference { get; init; }
}
