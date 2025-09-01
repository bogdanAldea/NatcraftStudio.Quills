using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Invites;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignInvitation;

public abstract class BaseCampaignInvitationHandler : IBaseCommandHandler<BaseCampaignInvitationCommand, Guid>
{
    private readonly IQuillsDbContext _context;

    protected BaseCampaignInvitationHandler(IQuillsDbContext context)
    {
        _context = context;
    }

    protected abstract Task HandleInvitationModifiedStatus(Campaign campaign, InviteId inviteId, CancellationToken cancellationToken);

    public async Task<Result<Guid>> Handle(BaseCampaignInvitationCommand request, CancellationToken cancellationToken)
    {
        var campaignWithInviteToUpdate = await _context.GetCampaignByIdWithInvitesAsync(request.CampaignId);
        
        if (campaignWithInviteToUpdate is null)
            return Result<Guid>.Failure(Error.NotFoundError("Campaign not found."));

        switch (request.StatusCode)
        {
            case InviteStatusCode.Accepted:
                await campaignWithInviteToUpdate.AcceptInvite(request.InviteId, cancellationToken);
                break;
            case InviteStatusCode.Declined:
                await campaignWithInviteToUpdate.DeclineInvite(request.InviteId, cancellationToken);
                break;
            case InviteStatusCode.Retracted:
                await campaignWithInviteToUpdate.RetractInvite(request.InviteId, cancellationToken);
                break;
        }
        
        await _context.Save(cancellationToken);
        
        return Result<Guid>.Success(campaignWithInviteToUpdate.Id.Value);
    }
}