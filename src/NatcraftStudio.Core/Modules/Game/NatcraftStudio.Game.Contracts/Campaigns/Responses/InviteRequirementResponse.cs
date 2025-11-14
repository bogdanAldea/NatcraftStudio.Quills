using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record InviteRequirementResponse
{
    public required EmailPropertyRequirement EmailAddressRequirement { get; init; }
    public required CollectionPropertyRequirement<IntVerbose> CampaignRoleRequirement { get; init; }
}