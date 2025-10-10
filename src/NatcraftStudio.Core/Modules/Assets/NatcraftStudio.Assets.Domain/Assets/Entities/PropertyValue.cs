using NatcraftStudio.Assets.Domain.Common;

namespace NatcraftStudio.Assets.Domain.Assets.Entities;

public class PropertyValue
{
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public string Value { get; set; } = null!;
}