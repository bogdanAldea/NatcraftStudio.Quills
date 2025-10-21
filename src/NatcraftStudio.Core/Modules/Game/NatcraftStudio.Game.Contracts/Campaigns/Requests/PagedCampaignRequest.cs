using FastEndpoints;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record PagedCampaignRequest
{
    [FromQuery]
    public required PagedRequest PagedRequest { get; init; }
}