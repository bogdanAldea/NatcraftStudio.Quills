using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record PagedSentInviteResponse : PagedResult<SentInviteResponse>;

public record SentInviteResponse
{
    public required Guid InviteId { get; init; }
    public required string EmailAddress { get; init; }
    public required string Status { get; init; }
    public required string CampaignRole { get; init; }
}