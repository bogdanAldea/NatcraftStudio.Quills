using NatcraftStudio.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;

public record CampaignDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}

public record PagedCampaignDto : PagedResult<CampaignDto>;