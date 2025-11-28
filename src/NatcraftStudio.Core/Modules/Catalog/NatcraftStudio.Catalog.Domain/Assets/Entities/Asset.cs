using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Assets.Events;
using NatcraftStudio.Catalog.Domain.Assets.ValueObjects;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Domain.Assets.Entities;

public class Asset : AggregateRoot, IEntity<AssetId>
{
    private readonly List<AssetTag> _tags = new();
    
    public static EnumVerbose<AssetPublicationCode>[] PublicationCodes =>
    [
        new EnumVerbose<AssetPublicationCode>() { Name = "To Draft", Value = AssetPublicationCode.ToDraft },
        new EnumVerbose<AssetPublicationCode>() { Name = "To Published", Value = AssetPublicationCode.ToPublished}
    ];
    
    public IReadOnlyCollection<AssetTag> Tags => _tags;
    
    public AssetId Id { get; init; }
    
    public LibraryId LibraryId { get; private set; }
    
    public AssetDefinitionId AssetDefinitionId { get; private set; }

    public AssetTemplateId AssetTemplateId { get; private set; }
    
    public AssetPublicationCode PublicationCode { get; private set; }

    public string Name { get; private set; } = null!;
    
    public string PictureUrl { get; private set; } = null!;

    public static Asset CreateCharacter(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId,
        string creatorId)
    {
        var character = CreateAsync(
            libraryId,
            assetDefinitionId);
        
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
        AssetDefinitionId assetDefinitionId)
    {
        var faction = CreateAsync(
            libraryId,
            assetDefinitionId);
        
        return faction;
    }
    
    public static Asset CreateLocationAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId)
    {
        var location = CreateAsync(
            libraryId,
            assetDefinitionId);
        
        return location;
    }
    
    public static Asset CreateArtefactAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId)
    {
        var artefact = CreateAsync(
            libraryId,
            assetDefinitionId);
        
        return artefact;
    }

    private static Asset CreateAsync(
        LibraryId libraryId,
        AssetDefinitionId assetDefinitionId)
    {
        var asset = new Asset
        {
            Id = new AssetId(Guid.NewGuid()),
            LibraryId = libraryId,
            AssetDefinitionId = assetDefinitionId,
        };

        return asset;
    }
}