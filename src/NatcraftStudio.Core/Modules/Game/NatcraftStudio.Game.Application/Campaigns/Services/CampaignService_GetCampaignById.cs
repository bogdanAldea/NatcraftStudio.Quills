using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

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

        if (campaign is null || campaign.Publication != PublicationCode.ToPublished)
            return HandleNotFoundFailure<CampaignResponse>($"Campaign with id {campaignIdGuid} not found.");

        var result = _campaignConverter.From(campaign, _fileStorageService.GetLocation());
        
        return HandleSuccess(result, "Campaign successfully retrieved.");
    }
}
