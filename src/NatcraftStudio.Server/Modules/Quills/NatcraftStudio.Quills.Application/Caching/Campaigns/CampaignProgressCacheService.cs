using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Quills.Application.Caching.Campaigns;

public class CampaignProgressCacheService : BaseProgressCacheService<CampaignStepCode, CampaignProgressModel>
{
    public CampaignProgressCacheService(
        IJsonMapperService jsonMapperService, 
        IUserSessionService uSerSessionService, 
        ICacheService cache) 
        : base(jsonMapperService, uSerSessionService, cache) { }

    protected override ResourceCode ResourceCode => ResourceCode.Campaign;
}