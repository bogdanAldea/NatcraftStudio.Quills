using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Assets.Domain;

public class PropertyDefinition : IEntity<PropertyDefinitionId>
{
    private readonly List<AssetProperty> _properties = new();
    
    public PropertyDefinitionId Id { get; init; }
    
    public Guid DefinedById { get; private set; }
    
    public EditorCode EditorCode { get; private set; }
    
    public string Name { get; private set; } = null!;
    
    public IReadOnlyList<AssetProperty> Properties => _properties;
}