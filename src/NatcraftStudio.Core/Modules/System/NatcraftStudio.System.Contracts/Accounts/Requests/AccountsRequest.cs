namespace NatcraftStudio.System.Contracts.Accounts.Requests;

public record AccountsRequest
{
    public required IReadOnlyCollection<string> IdentityIds { get; init; }
}