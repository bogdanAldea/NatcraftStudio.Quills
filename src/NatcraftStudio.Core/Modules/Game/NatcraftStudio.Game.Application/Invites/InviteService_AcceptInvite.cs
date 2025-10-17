using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.Invites;

public partial class InviteService
{
    public async Task<Result<Guid>> AcceptInviteAsync(InviteStatusChangeRequest request, CancellationToken cancellationToken)
    {
        var campaign = await GetCampaign(request.CampaignId, cancellationToken);

        if (campaign is null)
            return NotFoundFailure("Campaign not found.");
        
        var invite = await GetInvite(request.InviteId, cancellationToken);

        if (invite is null)
            return NotFoundFailure("Invite not found.");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var userIdentityId = new UserIdentityId(_userSessionService.GetLogInIdentity());
            
            invite.AcceptInviteAsync();
        
            Member member = campaign.AddPlayerMemberAsync(invite.InvitedPersonEmail, userIdentityId);
            Player player = Player.CreateAsync(campaign.Id, member.Id, userIdentityId);
        
            _playerRepository.CreatePlayer(player);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                invite.Id.Value, "Invite Accepted Successfully"));
        }
        catch (DomainValidationException exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.ValidationError(exception.Message, exception));
        }

        catch (Exception exception)
        {
            await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            return Result<Guid>.Failure(Error.InternalServerError(exception.Message, exception));
        }
    }
}