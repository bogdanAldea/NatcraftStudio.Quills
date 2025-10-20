namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record InviteSendRequest
{
    public int MemberRoleCode { get; set; }
    public required string InvitedPersonEmail { get; init; }
}