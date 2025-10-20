using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.BuildModels;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.Campaigns.Services;

public partial class CampaignService
{
    public async Task<Result<Guid>> AcceptInviteAsync(
        InviteStatusChangeRequest request,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        
        await _aggregateValidator.InviteStatusChangeRequestValidator
            .ValidateModelAsync(request, cancellationToken);
        
        try
        {
            var campaignId = new CampaignId(request.CampaignId);
            var inviteId = new InviteId(request.InviteId);
            var userIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity());
            
            var campaign = await GetCampaignWithInvitesAsync(campaignId, cancellationToken);

            if (campaign is null)
                return HandleCampaignNotFoundFailure(campaignId);

            var acceptedInvite = AcceptInvite(campaign, inviteId);
            var createdMember = CreateMember(acceptedInvite, campaign, userIdentityId);
            CreatePlayer(campaign, createdMember, userIdentityId);

            _campaignRepository.UpdateCampaign(campaign);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(
                Payload<Guid>.Create(inviteId.Value, $"Invite accepted successfully for campaign {campaignId.Value}"));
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

    private Invite AcceptInvite(Campaign campaign, InviteId inviteId)
    {
        return campaign.AcceptInvite(inviteId);
    }

    private Member CreateMember(Invite acceptedInvite, Campaign campaign, UserIdentityId userIdentityId)
    {
        var memberBuildModel = new MemberBuildModel
        {
            CampaignId = campaign.Id,
            UserIdentityId = userIdentityId,
            MemberRoleCode = acceptedInvite.MemberRoleCode,
            EmailAddress = acceptedInvite.InvitedPersonEmail
        };
        
        if (acceptedInvite.MemberRoleCode == MemberRoleCode.CoGameMaster ||
            acceptedInvite.MemberRoleCode == MemberRoleCode.GameMaster)
        {
            return campaign.AddGameMasterMemberAsync(memberBuildModel);
        }

        return campaign.AddPlayerMemberAsync(memberBuildModel);
    }

    private void CreatePlayer(Campaign campaign, Member member, UserIdentityId userIdentityId)
    {
        var player = Player.CreateAsync(
            campaign.Id, member.Id, userIdentityId);

        _playerRepository.CreatePlayer(player);
    }
}