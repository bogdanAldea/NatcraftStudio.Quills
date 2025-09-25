using NatcraftStudio.Quills.Domain.BuildModel.Invites;
using NatcraftStudio.Quills.Domain.Enums.Invites;
using NatcraftStudio.SharedKernel.Core.Base;
using CampaignId = NatcraftStudio.Quills.Domain.Common.CampaignId;
using InviteId = NatcraftStudio.Quills.Domain.Common.InviteId;

namespace NatcraftStudio.Quills.Domain.Entities.Invites;

public class Invite : IEntity<InviteId>
{
    public InviteId Id { get; init; }

    public CampaignId CampaignId { get; init; }

    public InviteStatusCode Status { get; private set; }

    public string SentToEmail { get; set; } = null!;

    public static async Task<Invite> Create(IInviteBuildModel model, CancellationToken cancellationToken)
    {
        var newInvite = new Invite
        {
            Id = new InviteId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            SentToEmail = model.SendToEmail,
            Status = InviteStatusCode.Pending,
        };

        return newInvite;
    }

    public async Task<Invite> MarkInviteAsAccepted(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Accepted;
        return this;
    }
    
    public async Task<Invite> MarkInviteAsDeclined(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Declined;
        return this;
    }
    
    public async Task<Invite> MarkInviteAsRetracted(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Retracted;
        return this;
    }

    public async Task<Invite> MarkInviteAsResent(CancellationToken cancellationToken)
    {
        Status = InviteStatusCode.Pending;
        return this;
    }
}