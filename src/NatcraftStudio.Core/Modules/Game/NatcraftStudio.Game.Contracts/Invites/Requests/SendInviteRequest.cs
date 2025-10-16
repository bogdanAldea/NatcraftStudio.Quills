namespace NatcraftStudio.Game.Contracts.Invites.Requests;

public record SendInviteRequest
{
    public required Guid CampaignId { get; init; }
    public required string InvitedPersonEmail { get; init; }
}