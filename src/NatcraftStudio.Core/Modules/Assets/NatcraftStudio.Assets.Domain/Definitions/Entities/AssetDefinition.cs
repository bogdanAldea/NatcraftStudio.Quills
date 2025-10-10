using NatcraftStudio.Assets.Domain.Assets.Enums;
using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Assets.Domain.Definitions.Entities;

public class AssetDefinition : IEntity<AssetDefinitionId>
{
    private readonly List<AssetProperty> _properties = new();
    
    public AssetDefinitionId Id { get; init; }
    
    public AssetCode AssetCode { get; init; }
    
    public string Name { get; init; } = null!;
    
    public IReadOnlyList<AssetProperty> Properties => _properties;
}