using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Identity.Domain.Accounts;

public record AccountBuildModel
{
    public IdentityId IdentityId { get; init; }
    
    public string Email { get; init; } = null!;

    public string FirstName { get; init; } = null!;

    public string? LastName { get; init; }
}