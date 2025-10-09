using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.BaseCampaignCache;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignPicture;

public class CacheCampaignPictureHandler : BaseCampaignCacheHandler<CacheCampaignPictureCommand>
{
    public CacheCampaignPictureHandler(
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cache, 
        ICampaignConverter converter) : base(cache, converter)
    { }

    protected override CreationStepCode CurrentlySavingStep => CreationStepCode.Picture;
    
    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignPictureCommand request)
    {
        throw new NotImplementedException();
    }
}