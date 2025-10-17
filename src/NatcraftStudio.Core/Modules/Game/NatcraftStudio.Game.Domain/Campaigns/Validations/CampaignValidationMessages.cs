namespace NatcraftStudio.Game.Domain.Campaigns.Validations;

public class CampaignValidationMessages
{
    public static class Title
    {
        public const string IsRequiredMessage = "Campaign Title is required";
        public const string MinLengthNotReachedMessage = "Campaign title minimum length not reached.";
        public const string MaxLengthExceededMessage = "Campaign title maximum length was exceeded.";
    }

    public static class Synopsys
    {
        public const string IsRequiredMessage = "Campaign Synopsis is required";
        public const string MinLengthNotReachedMessage = "Campaign Synopsis minimum length not reached.";
        public const string MaxLengthExceededMessage = "Campaign Synopsis maximum length was exceeded.";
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
    
    /*public const string CampaignSynopsisIsRequired = "Campaign Synopsis is required";
    public const string CampaignSynopsisMinimumLengthNotReached = "Campaign Synopsis minimum length not reached.";
    public const string CampaignSynopsisMaximumLengthExceeded = "Campaign Synopsis maximum length was exceeded.";
    
    public const string CampaignThemesIsRequired = "Campaign Themes is required";
    public const string CampaignPictureIsRequired = "Campaign picture is required";
    
    public const string CampaignPublicationIsRequired = "Campaign publication is required";
    
    public const string CampaignModeIsRequired = "Campaign mode is required";
    
    public const string CampaignInvitesNotAdded = "Invites created for the campaign were not added";
    public const string CampaignGameMasterUniqueFailure = "Cannot add more than one game master";
    public const string CampaignPlayerDuplicatedEmail = "";*/
}