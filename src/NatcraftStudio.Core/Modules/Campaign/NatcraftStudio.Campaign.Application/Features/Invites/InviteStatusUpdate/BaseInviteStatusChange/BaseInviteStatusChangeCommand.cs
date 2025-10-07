using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Invites.InviteStatusUpdate.BaseInviteStatusChange;

public record BaseInviteStatusChangeCommand : IBaseCommand<Guid>
{
    [Required]
    public CampaignId CampaignId { get; init; }
    
    [Required]
    public InviteId InviteId { get; init; }
}