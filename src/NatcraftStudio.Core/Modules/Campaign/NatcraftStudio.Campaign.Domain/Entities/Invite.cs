using NatcraftStudio.Campaign.Domain.Enums;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Domain.Entities;

public class Invite : IEntity<InviteId>
{
    public static EnumVerbose<InviteStatusCode>[] InviteStatusCodes =>
    [
        new EnumVerbose<InviteStatusCode>() { Name = "Accepted", Value = InviteStatusCode.Accepted },
        new EnumVerbose<InviteStatusCode>() { Name = "Pending", Value = InviteStatusCode.Pending },
        new EnumVerbose<InviteStatusCode>() { Name = "Declined", Value = InviteStatusCode.Declined },
        new EnumVerbose<InviteStatusCode>() { Name = "Retracted", Value = InviteStatusCode.Retracted },
    ];
    
    public InviteId Id { get; init; }

    public CampaignId CampaignId { get; set; }
    
    public InviteStatusCode StatusCode { get; set; }

    public string InvitedPersonEmail { get; set; } = null!;
}