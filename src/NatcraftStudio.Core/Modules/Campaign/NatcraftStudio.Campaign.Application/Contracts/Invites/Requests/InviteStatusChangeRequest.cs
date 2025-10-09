using System.ComponentModel.DataAnnotations;

namespace NatcraftStudio.Campaign.Application.Contracts.Invites.Requests;

public record InviteStatusChangeRequest
{
    [Required]
    public Guid CampaignId { get; init; }
    
    [Required]
    public Guid InviteId { get; init; }
}