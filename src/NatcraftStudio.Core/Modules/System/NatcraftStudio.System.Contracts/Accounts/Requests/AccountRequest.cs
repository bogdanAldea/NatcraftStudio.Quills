namespace NatcraftStudio.System.Contracts.Accounts.Requests;

public record AccountRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
}