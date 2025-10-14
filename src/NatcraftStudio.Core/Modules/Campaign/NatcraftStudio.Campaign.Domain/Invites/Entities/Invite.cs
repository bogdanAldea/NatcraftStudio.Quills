using NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Events;
using NatcraftStudio.Campaign.Domain.Invites.Validators;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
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

    public static Invite CreateAsync(InviteBuildModel model)
    {
        var inviteToSend = new Invite
        {
            Id = new InviteId(Guid.NewGuid()),
            CampaignId = model.CampaignId,
            StatusCode = InviteStatusCode.Pending,
            InvitedPersonEmail = model.InvitedPersonEmail,
        };
        
        return inviteToSend;
    }

    public Invite AcceptInviteAsync()
    {
        var allowedStatusCodes = new List<InviteStatusCode>() { InviteStatusCode.Pending };

        if (allowedStatusCodes.Contains(StatusCode))
        {
            StatusCode = InviteStatusCode.Accepted;
            return this;
        }
        
        var currentStatus = 
            InviteStatusCodes.Single(code => code.Value == StatusCode);
        
        throw new DomainException(
            $"Invites can be accepted only when they are pending. " +
            $"Current status: {currentStatus.Name}");
    }
    
    public Invite DeclineInviteAsync()
    {
        var allowedStatusCodes = new List<InviteStatusCode>() { InviteStatusCode.Pending };

        if (allowedStatusCodes.Contains(StatusCode))
        {
            StatusCode = InviteStatusCode.Declined;
            return this;
        }
        
        var currentStatus = 
            InviteStatusCodes.Single(code => code.Value == StatusCode);
        
        throw new DomainException(
            $"Invites can be declined only when they are pending." +
            $" Current status: {currentStatus.Name}");
    }
    
    public Invite RetractInviteAsync()
    {
        var allowedStatusCodes = new List<InviteStatusCode>() { InviteStatusCode.Pending };

        if (allowedStatusCodes.Contains(StatusCode))
        {
            StatusCode = InviteStatusCode.Retracted;
            return this;
        }

        var currentStatus = 
            InviteStatusCodes.Single(code => code.Value == StatusCode);
        
        throw new DomainException(
            $"Invites can be retracted only when they are pending. " +
            $"Current status: {currentStatus.Name}");
    }

    public Invite ResendInviteAsync()
    {
        var allowedStatusCodes = new List<InviteStatusCode>() { InviteStatusCode.Declined, InviteStatusCode.Retracted };

        if (allowedStatusCodes.Contains(StatusCode))
        {
            StatusCode = InviteStatusCode.Pending;
            return this;
        }
        
        var currentStatus = 
            InviteStatusCodes.Single(code => code.Value == StatusCode);
        
        throw new DomainException(
            $"Invites can be retracted only when they are declined or retracted. " +
            $"Current status: {currentStatus.Name}");
    }
}