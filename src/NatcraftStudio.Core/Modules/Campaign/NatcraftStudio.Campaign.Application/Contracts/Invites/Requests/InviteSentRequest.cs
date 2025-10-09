using System.ComponentModel.DataAnnotations;

namespace NatcraftStudio.Campaign.Application.Contracts.Invites.Requests;

public record InviteSentRequest
{
    [Required]
    public required Guid CampaignId { get; init; }

    [Required]
    [EmailAddress]
    public required string InvitedPersonEmail { get; init; }
}