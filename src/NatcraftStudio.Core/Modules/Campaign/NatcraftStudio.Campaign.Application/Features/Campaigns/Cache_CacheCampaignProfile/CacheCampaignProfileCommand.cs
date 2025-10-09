using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignProfile;

public record CacheCampaignProfileCommand : IBaseCommand<CampaignCacheResponse>
{
    public required string Title { get; init; }

    public string? Synopsys { get; init; }

    public required IReadOnlyCollection<string> Tags { get; init; } = new List<string>();
}