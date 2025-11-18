using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record MemberResponse
{
    public required Guid MemberId { get; init; }
    public required Guid CampaignId { get; init; }
    public required IntVerbose MemberRole { get; init; }
    public required string UserIdentityId { get; init; }
}