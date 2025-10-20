using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> ChangeCampaignActivityAsync(
        Guid campaignId,
        CampaignActivityChangeRequest request,
        CancellationToken cancellationToken)
    {
        await _aggregateValidator.CampaignActivityChangeRequestValidator
            .ValidateModelAsync(request, cancellationToken);
        
        try
        {
            Campaign? campaign = await GetCampaignById(campaignId, cancellationToken);

            if (campaign == null)
                return HandleCampaignNotFoundFailure(new CampaignId(campaignId));

            var convertedActivity = _campaignConverter.FromActivity(request.Activity);

            campaign.ChangeActivityStatus(convertedActivity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                campaign.Id.Value, "Campaign activity changed"));
        }
        catch (DomainValidationException exception)
        {
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }
    }
}