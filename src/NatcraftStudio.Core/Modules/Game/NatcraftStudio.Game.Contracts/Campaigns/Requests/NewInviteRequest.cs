namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record NewInviteRequest
{
    public int MemberRoleCode { get; set; }
    public required string InvitedPersonEmail { get; init; }
}