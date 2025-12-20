namespace NatcraftStudio.Game.Domain.Campaigns.Validations.Campaigns;

public class CampaignValidationConstants
{
    public static class Title
    {
        public const int MinLength = 2;
        public const int MaxLength = 20;
    }

    public static class Synopsis
    {
        public const int MinLength = 20;
        public const int MaxLength = 1000;
    }
    
    public static class Tags
    {
        public const int MinLength = 2;
        public const int MaxLength = 1000;
    }
}