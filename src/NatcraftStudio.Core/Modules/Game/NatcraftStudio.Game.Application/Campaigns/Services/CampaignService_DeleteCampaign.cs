using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<bool>> DeleteCampaignAsync(
        Guid campaignIdGuid, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(campaignIdGuid);

        await _aggregateValidator.ValidateCampaignId(campaignId);
        
        try
        {
            var campaign = await GetCampaignById(campaignId, cancellationToken);

            if (campaign is null)
                return HandleNotFoundFailure<bool>($"Campaign with id {campaignIdGuid} not found.");
            
            campaign.SoftDelete();

            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            
            return HandleSuccess(true, "Campaign successfully deleted.");
        }
        catch (DomainInvariantException exception)
        {
            return Result<bool>.Failure(Error.ValidationError(exception.Message, exception));
        }
    }
}