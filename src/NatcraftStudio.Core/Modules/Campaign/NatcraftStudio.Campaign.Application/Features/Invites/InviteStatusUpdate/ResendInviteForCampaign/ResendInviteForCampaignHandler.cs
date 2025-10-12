using NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Invites.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

namespace NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.ResendInviteForCampaign;

public class ResendInviteForCampaignHandler : BaseInviteStatusChangeHandler<ResendInviteForCampaignCommand>
{
    public ResendInviteForCampaignHandler(
        ICampaignDbContext context, 
        IUnitOfWork unitOfWork,
        IInviteRepository inviteRepository) 
        : base(context, unitOfWork, inviteRepository)
    {
    }

    protected override async Task HandleInvitationModifiedStatus(
        Domain.Campaigns.Entities.Campaign campaign, 
        Invite inviteToAccept, CancellationToken cancellationToken)
    {
        await inviteToAccept.ResendInviteAsync(cancellationToken);
    }
}
    
