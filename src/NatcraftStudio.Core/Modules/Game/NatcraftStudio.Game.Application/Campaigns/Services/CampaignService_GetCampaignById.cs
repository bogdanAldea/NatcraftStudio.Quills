using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);

        await _aggregateValidator.ValidateCampaignId(campaignId);
        
        Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

        if (campaign is null)
            return HandleCampaignNotFoundFailure<CampaignResponse>(campaignId);

        var result = _campaignConverter.From(campaign, _fileStorageService.GetLocation());
        
        return Result<CampaignResponse>.Success(
            Payload<CampaignResponse>.Create(result, "Campaign retrieved successfully."));
    }
}
