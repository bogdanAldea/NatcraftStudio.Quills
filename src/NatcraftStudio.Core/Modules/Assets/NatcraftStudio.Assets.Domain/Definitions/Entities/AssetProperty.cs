using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Assets.Domain.Definitions.Enums;

namespace NatcraftStudio.Assets.Domain.Definitions.Entities;

public class AssetProperty
{
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public MultiplicityCode MultiplicityCode { get; set; }
    
    public bool IsRequired { get; private set; }
    
    public int DisplayOrder { get; private set; }
}