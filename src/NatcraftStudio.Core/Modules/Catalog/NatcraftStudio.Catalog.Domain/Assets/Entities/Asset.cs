using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.BuildModels;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Catalog.Domain.Assets.Events;
using NatcraftStudio.Catalog.Domain.Assets.ValueObjects;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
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
    
    public AssetId Id { get; init; }
    
    public LibraryId LibraryId { get; private set; }

    public AssetCode AssetCode { get; private set; }
    
    public AssetDefinitionId AssetDefinitionId { get; private set; }

    public AssetTemplateId AssetTemplateId { get; private set; }
    
    public AssetPublicationCode PublicationCode { get; private set; }
    
    public IReadOnlyCollection<AssetTag> Tags => _tags;

    public string Name { get; private set; } = null!;
    
    public string PictureUrl { get; private set; } = null!;

    public bool IsArchived { get; private set; }

    public static Asset Create(AssetBuildModel model)
    {
        var asset = new Asset
        {
            Id = new AssetId(Guid.NewGuid()),
            Name = model.Name,
            PictureUrl = model.PictureUrl,
            AssetCode = model.AssetCode,
            PublicationCode = model.Publication,
            LibraryId = model.LibraryId,
            AssetDefinitionId = model.AssetDefinitionId,
            AssetTemplateId = model.AssetTemplateId,
        };
        
        var tags = model.Tags
            .Select(value => new AssetTag { OwnerId = asset.Id, Value = value });
        
        asset._tags.AddRange(tags);

        if (model.AssetCode == AssetCode.Character)
        {
            asset.AddDomainEvent(new CharacterAssetCreatedEvent
            {
                EventId = Guid.NewGuid(),
                AssetId = asset.Id,
                UserId = model.CreatorId.Value,
                OccurredOn = DateTime.UtcNow
            });
        }

        return asset;
    }

    public Asset Update(AssetBuildModel model)
    {
        if (PublicationCode == AssetPublicationCode.ToPublished && model.Publication == AssetPublicationCode.ToDraft)
            throw new DomainInvariantException("An asset that has already been published cannot be changed to Draft.");
        
        var tags = model.Tags
            .Select(value => new AssetTag { OwnerId = Id, Value = value });

        Name = model.Name;
        PictureUrl = model.PictureUrl;
        PublicationCode = model.Publication;
        LibraryId = model.LibraryId;
        AssetDefinitionId = model.AssetDefinitionId;
        AssetTemplateId = model.AssetTemplateId;
        
        _tags.Clear();
        _tags.AddRange(tags);
        
        return this;
    }

    public Asset Archive()
    {
        IsArchived = true;
        return this;
    }
}