using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Domain.Campaigns.BuildModels;

public record MemberBuildModel
{
    public required CampaignId CampaignId { get; init; }
    public required UserIdentityId UserIdentityId { get; init; }
    public required MemberRoleCode MemberRoleCode { get; init; }
    public required string EmailAddress { get; init; }
}