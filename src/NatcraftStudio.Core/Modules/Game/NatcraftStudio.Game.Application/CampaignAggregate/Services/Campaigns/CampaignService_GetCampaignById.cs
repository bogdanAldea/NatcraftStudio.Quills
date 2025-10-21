using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignId, 
        CancellationToken cancellationToken)
    {
        Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

        if (campaign is null)
            return HandleCampaignNotFoundFailure<CampaignResponse>(campaignId);

        var result = _campaignConverter.From(campaign);
        
        return Result<CampaignResponse>.Success(
            Payload<CampaignResponse>.Create(result, "Campaign retrieved successfully."));
    }
}
