using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Campaigns.Entities;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.AcceptInviteForCampaign;

public class AcceptInviteForCampaignHandler : BaseInviteStatusChangeHandler<AcceptInviteForCampaignCommand>
{
    public AcceptInviteForCampaignHandler(
        ICampaignDbContext context, 
        ITransactionManager transactionManager) 
        : base(context, transactionManager)
    {
    }

    protected override async Task HandleInvitationModifiedStatus(
        Domain.Campaigns.Entities.Campaign campaign, 
        Invite inviteToAccept, CancellationToken cancellationToken)
    {
        await inviteToAccept.AcceptInviteAsync(cancellationToken);
        
        Member member = await campaign.AddPlayerMemberAsync(inviteToAccept.InvitedPersonEmail, cancellationToken);
        Player player = await Player.CreateAsync(campaign.Id, member.Id, cancellationToken);
        
        await _context.CreatePlayerAsync(player, cancellationToken);
    }
}