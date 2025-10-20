namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record SendInviteRequest
{
    public int MemberRoleCode { get; set; }
    public required string InvitedPersonEmail { get; init; }
}