using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> RetractInviteAsync(       
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken)
    {
        await _aggregateValidator.InviteStatusChangeRequestValidator
            .ValidateModelAsync(request, cancellationToken);
        
        try
        {
            var campaignId = new CampaignId(request.CampaignId);
            var inviteId = new InviteId(request.InviteId);
        
            var campaign = await GetCampaignWithInvitesAsync(campaignId, cancellationToken);

            if (campaign is null)
                return HandleCampaignNotFoundFailure(campaignId);
        
            campaign.RetractInvite(inviteId);

            _campaignRepository.UpdateCampaign(campaign);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(inviteId.Value, $"Invite retracted successfully for campaign {campaignId.Value}"));
        }
        catch (DomainValidationException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            
            return Result<Guid>.Failure(
                Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            
            return Result<Guid>.Failure(
                Error.InternalServerError(exception.Message, exception));
        }
    }
}