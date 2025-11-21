using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> SendInviteAsync(Guid campaignIdGuid, NewInviteRequest request, CancellationToken cancellationToken)
    {
        await _aggregateValidator.ValidateNewInvite(request);
        
        await _gameUnitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
            
            var campaign = await GetCampaignWithInvitesAsync(campaignId, cancellationToken);

            if (campaign is null)
                return HandleNotFoundFailure<Guid>($"Campaign with id {campaignIdGuid} not found.");
            
            var model = CreateInvite(request, campaignId);
            var invite = campaign.SendInviteForUser(model);

            var notification = _campaignAggregateConverter.From(invite);
            await _inviteNotificationPublisher.NotifyInviteSentAsync(notification, cancellationToken);
            
            await _gameUnitOfWork.SaveChangesAsync(cancellationToken);
            await _gameUnitOfWork.CommitTransactionAsync(cancellationToken);
            
            return HandleSuccess(invite.Id.Value, "Invite sent successfully for campaign.");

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

    private InviteBuildModel CreateInvite(NewInviteRequest request, CampaignId campaignId)
    {
        var model = new InviteBuildModel
        { 
            CampaignId = campaignId, 
            MemberRoleCode = (MemberRoleCode)request.MemberRoleCode,
            InvitedPersonEmail = request.InvitedPersonEmail 
        };

        return model;
    }
}