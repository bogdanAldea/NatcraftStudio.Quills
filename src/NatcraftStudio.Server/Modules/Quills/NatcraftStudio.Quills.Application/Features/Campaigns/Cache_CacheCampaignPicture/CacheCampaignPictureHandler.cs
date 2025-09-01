using NacraftStudio.Api.Services.ImageStorage;
using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignCache;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignProfile;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignPicture;

public class CacheCampaignPictureHandler
    : BaseCampaignCacheHandler<CacheCampaignPictureCommand, CampaignStepCode, CampaignProgressModel, CampaignCacheResponse>
{
    private readonly IFileStorage _fileStorage;
    
    public CacheCampaignPictureHandler(
        BaseProgressCacheService<CampaignStepCode, CampaignProgressModel> cache, 
        IQuillsConverter converter, IFileStorage fileStorage) : base(cache, converter)
    {
        _fileStorage = fileStorage;
    }

    protected override CampaignStepCode CurrentlySavingStep => CampaignStepCode.Picture;
    
    protected override EnumVerboseRequired<CampaignStepCode>[] SupportedSteps => Campaign.Steps;
    
    protected override CampaignCacheResponse MapToResponse(CampaignProgressModel progress)
    {
        return _converter.From(progress);
    }

    protected override void HandleStepSaveProcess(CampaignProgressModel progress, CacheCampaignPictureCommand request)
    {
        var filename = $"campaigns/{Guid.NewGuid()}";
        var blob = _fileStorage.Prepare(request.File.Stream, filename, request.File.ContentType);
        progress.Picture = blob;
        progress.NextStep = CampaignStepCode.Settings;
    }
}