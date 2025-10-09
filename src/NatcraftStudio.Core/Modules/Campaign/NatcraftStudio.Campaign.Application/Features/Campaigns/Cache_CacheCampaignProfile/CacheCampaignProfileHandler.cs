using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.BaseCampaignCache;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignProfile;

public class CacheCampaignProfileHandler : BaseCampaignCacheHandler<CacheCampaignProfileCommand>
{
    public CacheCampaignProfileHandler(
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cache, 
        ICampaignConverter converter) : base(cache, converter)
    { }

    protected override CreationStepCode CurrentlySavingStep => CreationStepCode.Profile;
    
    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignProfileCommand request)
    {
        progress.Title = request.Title;
        progress.Synopsys = request.Synopsys;
        progress.Tags = request.Tags.ToList();
        progress.NextStep = CreationStepCode.Picture;
    }
}