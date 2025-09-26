using NatcraftStudio.Quills.Application.Features.Campaigns.Base.BaseCampaignInvitation;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.Common;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Invitation_RetractCampaignInvitation;

public class RetractCampaignInvitationHandler : BaseCampaignInvitationHandler
{
    public RetractCampaignInvitationHandler(IQuillsDbContext context) 
        : base(context) { }

    protected override async Task HandleInvitationModifiedStatus(
        Campaign campaign, 
        InviteId inviteId, 
        CancellationToken cancellationToken)
    {
        /*await campaign.RetractInvite(inviteId, cancellationToken);*/
    }
}