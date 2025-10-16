using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Entities;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    public PropertyDefinitionId Id { get; init; }
    
    public Guid DefinedById { get; private set; }
    
    public EditorCode EditorCode { get; private set; }

    public PropertyAction PropertyAction { get; private set; }
    
    public string Name { get; private set; } = null!;
}