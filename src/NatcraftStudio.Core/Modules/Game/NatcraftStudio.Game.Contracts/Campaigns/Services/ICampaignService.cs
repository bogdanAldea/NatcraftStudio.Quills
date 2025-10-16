using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Game.Contracts.Campaigns.Services;

public interface ICampaignService
{
    Task<Result<Guid>> CreateNewCampaign(CancellationToken cancellationToken);
}