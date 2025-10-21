using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<bool>> ClearCampaignCacheSessionAsync()
    {
        try
        {
            await _progressCacheService.ClearAsync();
            return Result<bool>.Success(
                Payload<bool>.Create(true, "Campaign cache session cleared."));
        }
        catch (Exception exception)
        {
            return Result<bool>.Failure(
                Error.InternalServerError(exception.Message, exception));
        }
    }
}