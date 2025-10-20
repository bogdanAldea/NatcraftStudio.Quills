using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> SendInviteAsync(Guid campaignIdGuid, InviteSendRequest request, CancellationToken cancellationToken)
    {
        await _aggregateValidator.InviteSendRequestValidator
            .ValidateModelAsync(request, cancellationToken);
        
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        try
        {
            var campaignId = new CampaignId(campaignIdGuid);
            
            var campaign = await GetCampaignWithInvitesAsync(campaignId, cancellationToken);

            if (campaign is null)
                return HandleCampaignNotFoundFailure(campaignId);
            
            var model = CreateInvite(request, campaignId);
            var invite = campaign.SendInviteForUser(model);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(invite.Id.Value, $"Invite sent successfully for campaign {campaignId.Value}"));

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

    private InviteBuildModel CreateInvite(InviteSendRequest request, CampaignId campaignId)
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