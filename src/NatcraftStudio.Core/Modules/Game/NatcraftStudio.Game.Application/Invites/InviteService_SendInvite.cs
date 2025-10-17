using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Game.Contracts.Invites.Requests;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Invites.BuildModels;
using NatcraftStudio.Game.Domain.Invites.Entities;

namespace NatcraftStudio.Game.Application.Invites;

public partial class InviteService
{
    public async Task<Result<Guid>> SendInviteAsync(SendInviteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var model = new InviteBuildModel
            { 
                CampaignId = new CampaignId(request.CampaignId), 
                MemberRoleCode = (MemberRoleCode)request.MemberRoleCode,
                InvitedPersonEmail = request.InvitedPersonEmail 
            };
            
            Invite invite = Invite.Create(model);
            
            _inviteRepository.CreateInvite(invite);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return Result<Guid>.Success(Payload<Guid>.Create(
                invite.Id.Value, "Invite Sent Successfully"));
        }
        catch (DomainValidationException exception)
        {
            return Result<Guid>.Failure(
                Error.ValidationError(exception.Message, exception));
        }
    }
}