using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Invites.BuildModels;
using NatcraftStudio.Game.Domain.Invites.Enums;

namespace NatcraftStudio.Game.Domain.Invites.Entities;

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
    
    public InviteStatusCode StatusCode { get; private set; }

    public MemberRoleCode MemberRoleCode { get; private set; }

    public string InvitedPersonEmail { get; init; } = null!;

    public static Invite Create(InviteBuildModel model)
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
        
        throw new DomainValidationException(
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
        
        throw new DomainValidationException(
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
        
        throw new DomainValidationException(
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
        
        throw new DomainValidationException(
            $"Invites can be retracted only when they are declined or retracted. " +
            $"Current status: {currentStatus.Name}");
    }
}