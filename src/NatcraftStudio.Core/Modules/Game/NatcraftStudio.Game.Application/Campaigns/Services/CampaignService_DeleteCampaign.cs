using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public Task<Result<bool>> DeleteCampaignAsync(
        Guid campaignId, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}