using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;

namespace NatcraftStudio.Game.Application.Campaigns.Services.WriteService;

public partial class CampaignWriteService
{
    public async Task<Result<bool>> DeleteCampaignAsync(Guid campaignIdGuid, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}