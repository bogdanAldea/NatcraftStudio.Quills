using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Assets.ValueObjects;

namespace NatcraftStudio.Catalog.Domain.Assets.BuildModels;

public record AssetBuildModel
{
    public required string Name { get; init; }

    public required string PictureUrl { get; init; }

    public required IReadOnlyCollection<string> Tags { get; init; }

    public required AssetPublicationCode Publication { get; init; }

    public required AssetCode AssetCode { get; init; }
    
    public required UserIdentityId CreatorId { get; init; }

    public required LibraryId LibraryId { get; init; }

    public required AssetDefinitionId AssetDefinitionId { get; init; }

    public required AssetTemplateId AssetTemplateId { get; init; }
}