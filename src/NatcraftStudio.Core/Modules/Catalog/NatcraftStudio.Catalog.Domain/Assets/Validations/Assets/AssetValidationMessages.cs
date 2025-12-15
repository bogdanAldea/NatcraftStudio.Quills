namespace NatcraftStudio.Catalog.Domain.Assets.Validations.Assets;

public class AssetValidationMessages
{
    public static class Id
    {
        public const string IsRequiredMessage = "Asset Id is required";
    }
    
    public static class LibraryId
    {
        public const string IsRequiredMessage = "Library Id is required";
    }
    
    public static class AssetDefinitionId
    {
        public const string IsRequiredMessage = "Asset definition Id is required";
    }
    
    public static class AssetTemplateId
    {
        public const string IsRequiredMessage = "Asset template Id is required";
    }

    public static class Name
    {
        public const string IsRequiredMessage = "Asset name is required";
        public const string MinLengthNotReachedMessage = "Asset name minimum length not reached.";
        public const string MaxLengthExceededMessage = "Asset name maximum length was exceeded.";
    }
    
    public static class Tags
    {
        public const string IsRequiredMessage = "Asset tags is required";
        public const string MinLengthNotReachedMessage = "Asset tags minimum length not reached.";
        public const string MaxLengthExceededMessage = "Asset tags maximum length was exceeded.";
    }
    
    public static class Picture
    {
        public const string IsRequiredMessage = "Asset picture is required";
    }
    
    public static class Publication
    {
        public const string IsRequiredMessage = "Asset publication is required";
        public const string NotValidEnumMessage = "Asset publication is not valid";
    }
}