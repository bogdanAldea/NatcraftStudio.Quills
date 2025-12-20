namespace NatcraftStudio.Catalog.Domain.Assets.Validations.Assets;

public class AssetValidationConstants
{
    public static class Name
    {
        public const int MinLength = 2;
        public const int MaxLength = 50;
    }
    
    public static class Tags
    {
        public const int MinLength = 2;
        public const int MaxLength = 1000;
    }
}