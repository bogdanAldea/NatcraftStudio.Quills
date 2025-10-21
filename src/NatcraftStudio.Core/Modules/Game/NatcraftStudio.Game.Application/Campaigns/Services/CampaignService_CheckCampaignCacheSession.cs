using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignCacheResponse?>> CheckCampaignCacheSessionAsync()
    {
        var progress = await _progressCacheService.GetAsync();

        CampaignCacheResponse? result = null;

        if (progress is not null)
        {
            result = _campaignConverter.From(progress);
            return Result<CampaignCacheResponse?>.Success(
                Payload<CampaignCacheResponse?>.Create(result, "Campaign cache session successfully retrieved."));
        }
        
        return Result<CampaignCacheResponse?>.Success(
            Payload<CampaignCacheResponse?>.Create(result, "There is no campaign cache session started yet."));
    }
}