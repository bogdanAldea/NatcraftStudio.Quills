using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignInvitation;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Invitation_RejectCampaignInvitation;

public class DeclineCampaignInvitationHandler : BaseCampaignInvitationHandler
{
    public DeclineCampaignInvitationHandler(IQuillsDbContext context) 
        : base(context) { }

    protected override async Task HandleInvitationModifiedStatus(
        Campaign campaign, 
        InviteId inviteId, 
        CancellationToken cancellationToken)
    {
        await campaign.DeclineInvite(inviteId, cancellationToken);
    }
}