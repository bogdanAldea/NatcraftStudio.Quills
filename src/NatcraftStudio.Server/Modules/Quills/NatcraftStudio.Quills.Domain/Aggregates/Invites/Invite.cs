using NatcraftStudio.Quills.Domain.BuildModel.Invites;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.Quills.Domain.Enums.Invites;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Invites;

public class Invite : AggregateRoot<InviteId>
{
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

        return await Task.Run(() => newInvite, cancellationToken);
    }

    public async Task<Invite> MarkInviteAsAccepted(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Accepted;
        return await Task.Run(() => this, cancellationToken);
    }
    
    public async Task<Invite> MarkInviteAsDeclined(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Declined;
        return await Task.Run(() => this, cancellationToken);
    }
    
    public async Task<Invite> MarkInviteAsRetracted(CancellationToken cancellationToken)
    {
        if (Status != InviteStatusCode.Pending)
            throw new InvalidOperationException("Invite is not pending anymore.");
        
        Status = InviteStatusCode.Retracted;
        return await Task.Run(() => this, cancellationToken);
    }

    public async Task<Invite> MarkInviteAsResent(CancellationToken cancellationToken)
    {
        Status = InviteStatusCode.Pending;
        return await Task.Run(() => this, cancellationToken);
    }
}