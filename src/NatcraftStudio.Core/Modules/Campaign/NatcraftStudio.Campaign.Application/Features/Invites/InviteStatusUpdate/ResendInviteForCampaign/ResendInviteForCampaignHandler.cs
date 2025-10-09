using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.ResendInviteForCampaign;

public class ResendInviteForCampaignHandler : BaseInviteStatusChangeHandler<ResendInviteForCampaignCommand>
{
    public ResendInviteForCampaignHandler(
        ICampaignDbContext context, 
        ITransactionManager transactionManager) 
        : base(context, transactionManager)
    {
    }

    protected override async Task HandleInvitationModifiedStatus(
        Domain.Campaigns.Entities.Campaign campaign, 
        Invite inviteToAccept, CancellationToken cancellationToken)
    {
        await inviteToAccept.ResendInviteAsync(cancellationToken);
    }
}
    
