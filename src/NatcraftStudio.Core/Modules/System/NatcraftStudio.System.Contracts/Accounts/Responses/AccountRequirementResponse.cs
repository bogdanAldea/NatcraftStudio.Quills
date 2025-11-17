using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.System.Contracts.Accounts.Responses;

public record AccountRequirementResponse
{
    public required StringPropertyRequirement FirstName { get; init; }
    public required StringPropertyRequirement LastName { get; init; }
}