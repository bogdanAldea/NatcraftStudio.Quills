using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_ClearCurrentCampaignCacheSession;

public class ClearCurrentCampaignCacheSessionHandler : IBaseCommandHandler<ClearCurrentCampaignCacheSessionCommand, string>
{
    private readonly BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> _cache;

    public ClearCurrentCampaignCacheSessionHandler(BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache)
    {
        _cache = cache;
    }

    public async Task<Result<string>> Handle(ClearCurrentCampaignCacheSessionCommand request, CancellationToken cancellationToken)
    {
        await _cache.ClearAsync();
        
        return Result<string>.Success("Campaign progress cleared successfully.");
    }
}