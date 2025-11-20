using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record PagedReceivedInviteResponse : PagedResult<ReceivedInvitesResponse>;

public record ReceivedInvitesResponse
{
    public required Guid InviteId { get; init; }
    public required Guid CampaignId { get; init; }
    public required string CampaignTitle { get; init; }
    public required string SentByUser { get; init; }
    public required IntVerbose Status { get; init; }
    public required IntVerbose CampaignRole { get; init; }
}