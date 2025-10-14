using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Domain.Assets.Entities;

public class PropertyValue
{
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public string Value { get; set; } = null!;
}