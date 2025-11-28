using NatcraftStudio.Catalog.Domain.__Common;

namespace NatcraftStudio.Catalog.Domain.Assets.ValueObjects;

public record AssetTag
{
    public AssetId OwnerId { get; set; }
    public required string Value { get; init; }
}