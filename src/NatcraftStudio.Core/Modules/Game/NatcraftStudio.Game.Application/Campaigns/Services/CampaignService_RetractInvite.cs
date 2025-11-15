using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> RetractInviteAsync(       
        InviteStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _aggregateValidator.ValidateInviteStatus(request);
        
        try
        {
            var campaignId = new CampaignId(request.CampaignId);
            var inviteId = new InviteId(request.InviteId);
        
            var campaign = await GetCampaignWithInvitesAsync(campaignId, cancellationToken);

            if (campaign is null)
                return HandleNotFoundFailure<Guid>($"Campaign with id {request.CampaignId} not found.");
        
            campaign.RetractInvite(inviteId);

            _campaignAggregateRepository.UpdateCampaign(campaign);

            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            await _gameUnitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(inviteId.Value, "Invite retracted successfully for campaign.");
        }
        catch (DomainInvariantException exception)
        {
            await _gameUnitOfWork.RollBackTransactionAsync(cancellationToken);
            
            return Result<Guid>.Failure(
                Error.ValidationError(exception.Message, exception));
        }
        catch (Exception exception)
        {
            await _gameUnitOfWork.RollBackTransactionAsync(cancellationToken);
            
            return Result<Guid>.Failure(
                Error.InternalServerError(exception.Message, exception));
        }
    }
}