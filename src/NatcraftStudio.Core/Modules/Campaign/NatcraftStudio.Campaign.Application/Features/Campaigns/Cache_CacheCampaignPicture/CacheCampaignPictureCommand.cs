using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignPicture;

public record CacheCampaignPictureCommand : BaseProgressRequest, IBaseCommand<CampaignCacheResponse>
{
    public required IApplicationFile File { get; init; }

    public string? Url { get; set; }
}