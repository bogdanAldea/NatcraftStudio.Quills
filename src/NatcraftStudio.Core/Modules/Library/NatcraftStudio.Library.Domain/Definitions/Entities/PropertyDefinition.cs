using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.Definitions.Enums;

namespace NatcraftStudio.Library.Domain.Definitions.Entities;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    public PropertyDefinitionId Id { get; init; }
    
    public Guid DefinedById { get; private set; }
    
    public EditorCode EditorCode { get; private set; }

    public PropertyAction PropertyAction { get; private set; }
    
    public string Name { get; private set; } = null!;
}