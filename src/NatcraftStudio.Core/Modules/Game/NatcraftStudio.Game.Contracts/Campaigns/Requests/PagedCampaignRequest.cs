using FastEndpoints;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record PagedCampaignRequest
{
    [QueryParam]
    public int PageSize { get; set; } = 6;

    [QueryParam]
    public int CurrentPage { get; set; } = 1;
}