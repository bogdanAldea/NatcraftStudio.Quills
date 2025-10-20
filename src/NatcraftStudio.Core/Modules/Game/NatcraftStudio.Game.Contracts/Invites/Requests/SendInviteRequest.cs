namespace NatcraftStudio.Game.Contracts.Invites.Requests;

public record SendInviteRequest
{
    public int MemberRoleCode { get; set; }
    public required string InvitedPersonEmail { get; init; }
}