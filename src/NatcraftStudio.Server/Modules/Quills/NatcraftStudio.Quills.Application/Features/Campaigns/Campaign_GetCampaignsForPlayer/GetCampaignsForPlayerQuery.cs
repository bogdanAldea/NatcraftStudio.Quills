using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignsForPlayer;

public record GetCampaignsForPlayerQuery : IBaseQuery<PagedCampaignDto>
{
    public PagedRequest PagedRequest { get; init; }
}