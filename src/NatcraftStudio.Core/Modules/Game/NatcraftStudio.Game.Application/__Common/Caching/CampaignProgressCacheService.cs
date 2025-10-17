using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.__Common.Caching;

public class CampaignProgressCacheService : BaseProgressCacheService<CampaignCreationStepCode, CampaignProgressModel>
{
    public CampaignProgressCacheService(
        IJsonMapperService jsonMapperService, 
        IUserSessionService uSerSessionService, 
        ICacheService cache) 
        : base(jsonMapperService, uSerSessionService, cache) { }

    protected override CachingResourceCode ResourceCode => CachingResourceCode.Campaign;
}