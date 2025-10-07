using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Campaign.Application.Caching;

public class CampaignProgressCacheService : BaseProgressCacheService<CreationStepCode, CampaignProgressModel>
{
    public CampaignProgressCacheService(
        IJsonMapperService jsonMapperService, 
        IUserSessionService uSerSessionService, 
        ICacheService cache) 
        : base(jsonMapperService, uSerSessionService, cache) { }

    protected override CachingResourceCode ResourceCode => CachingResourceCode.Campaign;
}