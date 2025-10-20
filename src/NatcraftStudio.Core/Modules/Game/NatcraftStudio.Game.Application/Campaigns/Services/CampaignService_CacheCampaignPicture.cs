using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignCacheResponse>> CacheCampaignPictureAsync(
        CacheCampaignPictureRequest request, 
        CancellationToken cancellationToken)
    {
        var progress = await GetProgressModel();
        
        if (progress is null)
            return HandleNotFoundProgress();
        
        RegisterCompletedStep(progress, CampaignCreationStepCode.Profile);
        
        await SetPicture(progress, request, cancellationToken);
        
        return await HandleSavedStepResult(progress);
    }
    
    private async Task SetPicture(CampaignProgressModel progress, CacheCampaignPictureRequest request, CancellationToken cancellationToken)
    {
        var filename = $"campaigns/{Guid.NewGuid()}";
        var blob = await _fileStorageService.PrepareBlob(request.File, cancellationToken);
        progress.Picture = blob;
        progress.NextStep = CampaignCreationStepCode.Picture;
    }
}