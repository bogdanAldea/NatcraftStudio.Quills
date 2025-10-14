using NatcraftStudio.Assets.Domain.Definitions.Enums;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Domain.Definitions.Entities;

public class AssetProperty
{
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public MultiplicityCode MultiplicityCode { get; set; }
    
    public bool IsRequired { get; private set; }
    
    public int DisplayOrder { get; private set; }
}