using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.BaseCampaignCache;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignSettings;

public class CacheCampaignSettingsHandler : BaseCampaignCacheHandler<CacheCampaignSettingsCommand>
{
    public CacheCampaignSettingsHandler(
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cache, 
        ICampaignConverter converter) : base(cache, converter)
    { }

    protected override CreationStepCode CurrentlySavingStep => CreationStepCode.Settings;
    
    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignSettingsCommand request)
    {
        progress.Publication = _converter.FromPublication(request.Publication);
        progress.Mode = _converter.FromMode(request.Mode);
        progress.NextStep = CreationStepCode.None;
    }
}