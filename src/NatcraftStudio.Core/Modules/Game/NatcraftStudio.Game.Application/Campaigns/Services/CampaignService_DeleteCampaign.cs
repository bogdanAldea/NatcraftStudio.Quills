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
                return HandleCampaignNotFoundFailure<bool>(campaignId);
            
            campaign.SoftDelete();

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<bool>.Success(Payload<bool>.Create(
                true, "Campaign successfully deleted."));
        }
        catch (DomainValidationException exception)
        {
            return Result<bool>.Failure(Error.ValidationError(exception.Message, exception));
        }
    }
}