namespace NatcraftStudio.Infrastructure.Internal.IdentityModule.Responses;

public record AccountInternalResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required string Initials { get; init; }
}