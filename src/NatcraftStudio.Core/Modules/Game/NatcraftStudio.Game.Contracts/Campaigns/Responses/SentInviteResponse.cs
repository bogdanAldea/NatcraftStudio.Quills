using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record PagedSentInviteResponse : PagedResult<SentInviteResponse>;

public record SentInviteResponse
{
    public required Guid InviteId { get; init; }
    public required Guid CampaignId { get; init; }
    public required string EmailAddress { get; init; }
    public required IntVerbose Status { get; init; }
    public required IntVerbose CampaignRole { get; init; }
}