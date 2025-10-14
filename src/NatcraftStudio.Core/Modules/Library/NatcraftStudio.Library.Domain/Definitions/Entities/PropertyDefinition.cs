using NatcraftStudio.Assets.Domain.Definitions.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Domain.Definitions.Entities;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    private readonly List<AssetProperty> _properties = new();
    
    public PropertyDefinitionId Id { get; init; }
    
    public Guid DefinedById { get; private set; }
    
    public EditorCode EditorCode { get; private set; }

    public PropertyAction PropertyAction { get; private set; }
    
    public string Name { get; private set; } = null!;
    
    public IReadOnlyList<AssetProperty> Properties => _properties;
}