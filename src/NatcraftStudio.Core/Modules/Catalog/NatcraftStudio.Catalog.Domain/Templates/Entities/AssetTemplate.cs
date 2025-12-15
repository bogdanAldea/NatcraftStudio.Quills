using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Templates.Entities;

public class AssetTemplate : AggregateRoot, IEntity<AssetTemplateId>
{
    private static readonly Source _system = new(
        Guid.Parse("61e1452e-6af5-42e1-b8cd-c77eccc88396"), 
        "System"
        );
    
    public AssetTemplateId Id { get; init; }
    public AssetDefinitionId AssetDefinitionId { get; private set; }
    public string Name { get; init; } = null!;

    public Source Source { get; init; } = null!;

    public static AssetTemplate CreateSystemAssetTemplate(
        AssetDefinitionId assetDefinitionId, 
        string name)
        => Create(assetDefinitionId, name, _system);

    public static AssetTemplate Create(
        AssetDefinitionId assetDefinitionId, 
        string name,
        Source source)
    {
        return new AssetTemplate
        {
            Id = new AssetTemplateId(Guid.NewGuid()),
            AssetDefinitionId = assetDefinitionId,
            Name = name,
            Source = source
        };
    }
}