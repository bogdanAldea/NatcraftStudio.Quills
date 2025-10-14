using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.BaseCampaignCache;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignPicture;

public class CacheCampaignPictureHandler : BaseCampaignCacheHandler<CacheCampaignPictureCommand>
{
    private readonly IImageStorageService _imageStorageService;
    
    public CacheCampaignPictureHandler(
        BaseProgressCacheService<CreationStepCode, CampaignProgressModel> cache, 
        ICampaignConverter converter, 
        IImageStorageService imageStorageService) : base(cache, converter)
    {
        _imageStorageService = imageStorageService;
    }

    protected override CreationStepCode CurrentlySavingStep => CreationStepCode.Picture;
    
    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignPictureCommand request)
    {
        var blob = _imageStorageService.PrepareBlob(request.File.Stream, Guid.NewGuid().ToString());
        progress.Picture = blob;
        progress.NextStep = CreationStepCode.None;
    }
}