using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CheckCampaignCacheSession;

public class CheckCampaignCacheSessionHandler : IBaseQueryHandler<CheckCampaignCacheSessionQuery, CampaignCacheResponse?>
{
    private readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;
    private readonly IQuillsConverter _converter;

    public CheckCampaignCacheSessionHandler(
        IQuillsConverter converter, 
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache)
    {
        _converter = converter;
        _cache = cache;
    }

    public async Task<Result<CampaignCacheResponse?>> Handle(CheckCampaignCacheSessionQuery request, CancellationToken cancellationToken)
    {
        CampaignProgressModel? progress = await _cache.GetAsync();

        CampaignCacheResponse? mapped = progress is not null ? _converter.From(progress) : null;
        
        return Result<CampaignCacheResponse?>.Success(mapped);
    }
}