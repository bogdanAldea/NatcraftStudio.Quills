namespace NatcraftStudio.Game.Domain.Campaigns.Validations.Invites;

public class InviteValidationMessages
{
    public static class EmailAddress
    {
        public const string IsRequiredMessage = "Email Address is required";
        public const string NotValidEmailMessage = "Email Address is not valid";
        public const string MaxLengthExceededMessage = "Email Address is too long";
    }
    
    public static class CampaignRole 
    {
        public const string IsRequiredMessage = "Campaign Role is required";
    }
}