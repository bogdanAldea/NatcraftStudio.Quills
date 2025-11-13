using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Properties.Entities;

public class AssetProperty : IEntity<AssetPropertyId>
{
    public AssetPropertyId Id { get; init; }
    
    public AssetTemplateId AssetTemplateId { get; private set; }
    
    public PropertyDefinitionId PropertyDefinitionId { get; private set; }

    public MultiplicityCode MultiplicityCode { get; set; }
    
    public bool IsRequired { get; private set; }
    
    public int DisplayOrder { get; private set; }
}