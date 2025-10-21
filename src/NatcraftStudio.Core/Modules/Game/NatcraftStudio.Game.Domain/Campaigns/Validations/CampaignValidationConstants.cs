namespace NatcraftStudio.Game.Domain.Campaigns.Validations;

public class CampaignValidationConstants
{
    public static class Title
    {
        public const int MinLength = 2;
        public const int MaxLength = 20;
    }

    public static class Synopsys
    {
        public const int MinLength = 20;
        public const int MaxLength = 1000;
    }
}