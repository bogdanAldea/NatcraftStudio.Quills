using NatcraftStudio.Catalog.Domain.__Common;

namespace NatcraftStudio.Catalog.Domain.Assets.Entities;

public record PropertyValue
{
    public AssetId AssetId { get; init; }
    
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public string Value { get; set; } = null!;
}