using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Events;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Catalog.Domain.Assets.Entities;

public class Asset : AggregateRoot, IEntity<AssetId>
{
    private readonly List<PropertyValue> _propertyValues = new();

    public AssetId Id { get; init; }

    public LibraryId LibraryId { get; private set; }
    public AssetDefinitionId AssetDefinitionId { get; private set; }

    public AssetTemplateId AssetTemplateId { get; private set; }

    public IReadOnlyCollection<PropertyValue> PropertyValues => _propertyValues;

    public static Asset CreateCharacter(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        string creatorId,
        CancellationToken cancellationToken)
    {
        var character = CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        character.AddDomainEvent(new CharacterAssetCreatedEvent
        {
            EventId = Guid.NewGuid(),
            AssetId = character.Id,
            UserId = creatorId,
            OccurredOn = DateTime.UtcNow
        });
        
        return character;
    }
    
    public static Asset CreateFactionAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var faction = CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return faction;
    }
    
    public static Asset CreateLocationAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var location = CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return location;
    }
    
    public static Asset CreateArtefactAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var artefact = CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return artefact;
    }

    private static Asset CreateAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var asset = new Asset
        {
            Id = new AssetId(Guid.NewGuid()),
            LibraryId = libraryId,
            AssetDefinitionId = assetDefinitionId,
        };

        foreach (var property in propertyValues)
        {
            asset._propertyValues.Add(property);
        }

        return asset;
    }
}