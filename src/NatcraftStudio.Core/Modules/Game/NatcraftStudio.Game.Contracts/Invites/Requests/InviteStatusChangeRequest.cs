using System.ComponentModel.DataAnnotations;

namespace NatcraftStudio.Game.Contracts.Invites.Requests;

public record InviteStatusChangeRequest
{
    [Required]
    public Guid CampaignId { get; init; }
    
    [Required]
    public Guid InviteId { get; init; }
}