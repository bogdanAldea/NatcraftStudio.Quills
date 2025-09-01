using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Entities.Invites;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Invitation_SendCampaignInvitation;

public class SendCampaignInvitationHandler : IBaseCommandHandler<SendCampaignInvitationCommand, Guid>
{
    private readonly IQuillsDbContext _context;

    public SendCampaignInvitationHandler(IQuillsDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(SendCampaignInvitationCommand request, CancellationToken cancellationToken)
    {
        var campaignToSendInviteFor = await GetCampaign(request.CampaignId);

        if (campaignToSendInviteFor == null)
            return HandleCampaignNotFoundError();
        
        var inviteToSend = await CreateInviteToBeSent(request, cancellationToken);
        
        await campaignToSendInviteFor.SendInviteToUser(inviteToSend, cancellationToken);

        return HandleInviteSendSuccess(campaignToSendInviteFor);
    }

    private async Task<Campaign?> GetCampaign(CampaignId id)
    {
        return await _context.GetCampaignByIdAsync(id);
    }

    private async Task<Invite> CreateInviteToBeSent(SendCampaignInvitationCommand request, CancellationToken cancellationToken)
    {
        return await Invite.Create(request, cancellationToken);
    }

    private Result<Guid> HandleCampaignNotFoundError()
    {
        return Result<Guid>.Failure(Error.NotFoundError("Campaign not found"));
    }
    
    private Result<Guid> HandleInviteSendSuccess(Campaign campaignToSendInviteFor)
    {
        return Result<Guid>.Success(campaignToSendInviteFor.Id.Value);
    }
}