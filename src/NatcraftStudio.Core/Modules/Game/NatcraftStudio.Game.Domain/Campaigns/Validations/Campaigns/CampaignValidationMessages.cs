namespace NatcraftStudio.Game.Domain.Campaigns.Validations.Campaigns;

public class CampaignValidationMessages
{
    public static class Id
    {
        public const string IsRequiredMessage = "Campaign Id is required";
    }
    
    public static class Title
    {
        public const string IsRequiredMessage = "Campaign Title is required";
        public const string MinLengthNotReachedMessage = "Campaign title minimum length not reached.";
        public const string MaxLengthExceededMessage = "Campaign title maximum length was exceeded.";
    }

    public static class Synopsis
    {
        public const string IsRequiredMessage = "Campaign Synopsis is required";
        public const string MinLengthNotReachedMessage = "Campaign Synopsis minimum length not reached.";
        public const string MaxLengthExceededMessage = "Campaign Synopsis maximum length was exceeded.";
    }

    public static class Tags
    {
        public const string IsRequiredMessage = "Campaign Tags is required";
        public const string MinLengthNotReachedMessage = "Campaign Tags minimum length not reached.";
        public const string MaxLengthExceededMessage = "Campaign Tags maximum length was exceeded.";
    }

    public static class Picture
    {
        public const string IsRequiredMessage = "Campaign picture is required";
    }

    public static class Mode
    {
        public const string IsRequiredMessage = "Campaign mode is required";
        public const string NotValidEnumMessage = "Campaign mode is not valid";
    }

    public static class Publication
    {
        public const string IsRequiredMessage = "Campaign publication is required";
        public const string NotValidEnumMessage = "Campaign publication is not valid";
    }
    
    public static class GmMemberType
    {
        public const string IsRequiredMessage = "Campaign GmMemberType is required";
        public const string NotValidEnumMessage = "Campaign GmMemberType is not valid";
    }
}