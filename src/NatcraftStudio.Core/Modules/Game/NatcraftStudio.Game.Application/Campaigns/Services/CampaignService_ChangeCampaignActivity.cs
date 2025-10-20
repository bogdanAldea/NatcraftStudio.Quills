using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignId, 
        IntVerbose activity, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}