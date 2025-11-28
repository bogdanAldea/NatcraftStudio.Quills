namespace NatcraftStudio.System.Contracts.Accounts.Responses;

public record AccountResponse
{
    public required Guid Id { get; init; }
    public required string UserIdentityId { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required string Initials { get; init; }
}