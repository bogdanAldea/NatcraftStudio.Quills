using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Assets.Domain.Events;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Assets.Domain.Assets.Entities;

public class Asset : AggregateRoot, IEntity<AssetId>
{
    private static readonly List<PropertyValue> _propertyValues = new();

    public AssetId Id { get; init; }

    public LibraryId LibraryId { get; private set; }
    public AssetDefinitionId AssetDefinitionId { get; private set; }

    public IReadOnlyCollection<PropertyValue> PropertyValues => _propertyValues;

    public static async Task<Asset> CreateCharacterAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        string creatorId,
        CancellationToken cancellationToken)
    {
        var character = await CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        character.AddDomainEvent(new PlayableCharacterCreatedEvent
        {
            EventId = Guid.NewGuid(),
            AssetId = character.Id,
            UserId = creatorId,
            OccurredOn = DateTime.UtcNow
        });
        
        return character;
    }
    
    public static async Task<Asset> CreateFactionAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var faction = await CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return faction;
    }
    
    public static async Task<Asset> CreateLocationAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var location = await CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return location;
    }
    
    public static async Task<Asset> CreateArtefactAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        IReadOnlyCollection<PropertyValue> propertyValues,
        CancellationToken cancellationToken)
    {
        var artefact = await CreateAsync(
            libraryId,
            assetDefinitionId,
            propertyValues, 
            cancellationToken);
        
        return artefact;
    }

    private static async Task<Asset> CreateAsync(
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
        
        _propertyValues.AddRange(propertyValues);

        return await Task.FromResult(asset);
    }
}