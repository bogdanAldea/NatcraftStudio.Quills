using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignInvitation;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.Common;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Invitation_AcceptCampaignInvitation;

public class AcceptCampaignInvitationHandler : BaseCampaignInvitationHandler
{
    public AcceptCampaignInvitationHandler(IQuillsDbContext context) 
        : base(context) { }

    protected override async Task HandleInvitationModifiedStatus(
        Campaign campaign, 
        InviteId inviteId, 
        CancellationToken cancellationToken)
    {
        /*await campaign.AcceptInvite(inviteId, cancellationToken);*/
    }
}