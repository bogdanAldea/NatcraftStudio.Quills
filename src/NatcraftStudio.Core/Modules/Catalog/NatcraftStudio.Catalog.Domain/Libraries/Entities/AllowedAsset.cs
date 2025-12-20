using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.Entities;

public record AllowedAsset
{
    public LibraryId LibraryId { get; init; }
    public AssetCode AssetCode { get; init; }
}