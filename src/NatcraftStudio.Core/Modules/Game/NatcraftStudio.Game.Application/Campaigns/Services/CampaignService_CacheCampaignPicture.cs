using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignCacheResponse>> CacheCampaignPicture(
        CacheCampaignPictureRequest request, 
        CancellationToken cancellationToken)
    {
        var progress = await GetProgressModel();
        
        if (progress is null)
            return HandleNotFoundProgress();
        
        RegisterCompletedStep(progress, CampaignCreationStepCode.Profile);
        
        SetPicture(progress, request);
        
        return await HandleSavedStepResult(progress);
    }
    
    private void SetPicture(CampaignProgressModel progress, CacheCampaignPictureRequest request)
    {
        var filename = $"campaigns/{Guid.NewGuid()}";
        var blob = _imageStorageService.PrepareBlob(request.File.Stream, filename);
        progress.Picture = blob;
        progress.NextStep = CampaignCreationStepCode.Picture;
    }
}