namespace NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleFailureMessages;

public partial class RuleFailureMessages
{
    public const string InviteStatusCodeForAcceptedInvalid = "Invites can be accepted only when are in Pending status";
    public const string InviteStatusCodeForDeclinedInvalid = "Invites can be declined only when are in Pending status";
    public const string InviteStatusCodeForPendingInvalid = "Invites can be pending only if they were retracted or declined beforehand.";
    public const string InviteStatusCodeForRetractedInvalid = "Invites can be retracted only when are in Pending status";
}