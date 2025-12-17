using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.BuildModels;

public record LibraryBuildModel
{
    public required CampaignId CampaignId { get; init; }

    public required UserIdentityId CreatedByUser { get; init; }

    public required LibraryPrivacyCode LibraryPrivacyCode { get; init; }

    public required LibraryPublicationCode LibraryPublicationCode { get; init; }

    public required IReadOnlyCollection<AllowedAssetBuildModel> AllowedAssets { get; init; }
    
    public required string Name { get; init; }
}

public record AllowedAssetBuildModel
{
    public required AssetCode AssetCode { get; init; }
}