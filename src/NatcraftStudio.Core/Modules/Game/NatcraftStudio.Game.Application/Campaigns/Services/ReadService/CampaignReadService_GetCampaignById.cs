using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services.ReadService;

public partial class CampaignReadService
{
    public async Task<Result<CampaignResponse>> GetCampaignByIdAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
        
            Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

            if (campaign is null)
                return HandleNotFoundFailure<CampaignResponse>($"Campaign with id {campaignIdGuid} not found.");

            var result = _campaignAggregateConverter.From(campaign, _fileStorageService.GetLocation());
        
            return HandleSuccess(result, "Campaign successfully retrieved.");
        }
        catch (Exception exception)
        {
            return HandleInternalServerError<CampaignResponse>(exception.Message);
        }
    }
}