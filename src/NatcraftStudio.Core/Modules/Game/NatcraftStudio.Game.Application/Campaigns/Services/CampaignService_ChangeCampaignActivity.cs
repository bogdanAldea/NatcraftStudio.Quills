using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignIdGuid,
        CampaignActivityRequest request,
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);

        await _aggregateValidator.ValidateCampaignId(campaignId);
        
        await _aggregateValidator.ValidateCampaignActivity(request);
        
        try
        {
            Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

            if (campaign == null)
                return HandleNotFoundFailure<Guid>($"Campaign with id {campaignIdGuid} not found.");

            var convertedActivity = _campaignAggregateConverter.FromActivity(request.Activity);

            campaign.ChangeActivityStatus(convertedActivity.Value);

            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            
            return HandleSuccess(campaign.Id.Value, "Campaign activity changed successfully.");
        }
        catch (DomainInvariantException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
    }
}