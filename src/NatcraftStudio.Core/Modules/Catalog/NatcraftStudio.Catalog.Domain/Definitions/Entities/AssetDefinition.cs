using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Entities;

public class AssetDefinition : AggregateRoot, IEntity<AssetDefinitionId>
{
    private readonly List<AssetProperty> _properties = new();
    
    public AssetDefinitionId Id { get; init; }

    public CampaignId CampaignId { get; init; }
    
    public AssetCode AssetCode { get; init; }
    
    public string Name { get; init; } = null!;
    
    public IReadOnlyList<AssetProperty> Properties => _properties;

    public static IReadOnlyList<AssetDefinition> CreateDefinitions(CampaignId campaignId)
    {
        return new List<AssetDefinition>()
        {
            CreateArtefactDefinition(campaignId),
            CreateCharacterDefinition(campaignId),
            CreateFactionDefinition(campaignId),
            CreateLocationDefinition(campaignId)
        };
    }

    private static AssetDefinition CreateCharacterDefinition(CampaignId campaignId)
        => CreateAssetDefinition(campaignId, AssetCode.Character, "Character");

    private static AssetDefinition CreateFactionDefinition(CampaignId campaignId)
        => CreateAssetDefinition(campaignId, AssetCode.Faction, "Faction");

    private static AssetDefinition CreateLocationDefinition(CampaignId campaignId)
        => CreateAssetDefinition(campaignId, AssetCode.Location, "Location");

    private static AssetDefinition CreateArtefactDefinition(CampaignId campaignId)
        => CreateAssetDefinition(campaignId, AssetCode.Artefact, "Artefact");

    private static AssetDefinition CreateAssetDefinition(CampaignId campaignId, AssetCode assetCode, string name)
    {
        return new AssetDefinition
        {
            Id = new AssetDefinitionId(Guid.NewGuid()),
            CampaignId = campaignId,
            AssetCode = assetCode,
            Name = name,
        };
    }
}