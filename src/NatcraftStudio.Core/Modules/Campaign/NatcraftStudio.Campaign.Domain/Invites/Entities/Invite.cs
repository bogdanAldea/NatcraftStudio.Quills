using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Events;
using NatcraftStudio.Campaign.Domain.Invites.Validators;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Domain.Invites.Entities;

public class Invite : AggregateRoot, IEntity<InviteId>
{
    public static EnumVerbose<InviteStatusCode>[] InviteStatusCodes =>
    [
        new EnumVerbose<InviteStatusCode>() { Name = "Accepted", Value = InviteStatusCode.Accepted },
        new EnumVerbose<InviteStatusCode>() { Name = "Pending", Value = InviteStatusCode.Pending },
        new EnumVerbose<InviteStatusCode>() { Name = "Declined", Value = InviteStatusCode.Declined },
        new EnumVerbose<InviteStatusCode>() { Name = "Retracted", Value = InviteStatusCode.Retracted },
    ];

    public InviteId Id { get; init; }

    public CampaignId CampaignId { get; init; }
    
    public InviteStatusCode StatusCode { get; set; }

    public string InvitedPersonEmail { get; init; } = null!;

    public static async Task<Invite> CreateAsync(InviteBuildModel model, CancellationToken cancellationToken)
    {
        var inviteToSend = new Invite
        {
            Id = new InviteId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            StatusCode = InviteStatusCode.Pending,
            InvitedPersonEmail = model.InvitedPersonEmail,
        };

        await new InviteValidator()
            .ValidateDomainModelAsync(inviteToSend, cancellationToken);
        
        return inviteToSend;
    }

    public async Task<Invite> AcceptInviteAsync(CancellationToken cancellationToken)
    {
        StatusCode = InviteStatusCode.Accepted;

        await new InviteValidator()
            .ValidateForStatusChange()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        return this;
    }
    
    public async Task<Invite> DeclineInviteAsync(CancellationToken cancellationToken)
    {
        StatusCode = InviteStatusCode.Declined;

        await new InviteValidator()
            .ValidateForStatusChange()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        return this;
    }
    
    public async Task<Invite> RetractInviteAsync(CancellationToken cancellationToken)
    {
        StatusCode = InviteStatusCode.Retracted;

        await new InviteValidator()
            .ValidateForStatusChange()
            .ValidateDomainModelAsync(this, cancellationToken);
        
        return this;
    }

    public async Task<Invite> ResendInviteAsync(CancellationToken cancellationToken)
    {
        StatusCode = InviteStatusCode.Pending;
        
        await new InviteValidator()
            .ValidateForStatusChange()
            .ValidateDomainModelAsync(this, cancellationToken);

        return this;
    }
}