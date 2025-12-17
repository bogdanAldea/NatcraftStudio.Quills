using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Assets.Converters.Assets;

public class AssetConverter : IAssetConverter
{
    public IntVerbose From(EnumVerbose<AssetPublicationCode> publication)
    {
        return new IntVerbose
        {
            Name = publication.Name,
            Value = (int)publication.Value
        };
    }

    public AssetResponse From(Asset asset, string location)
    {
        var publication = Asset.PublicationCodes
            .Single(code => code.Value == asset.PublicationCode);

        return new AssetResponse
        {
            Id = asset.Id.Value,
            Name = asset.Name,
            Tags = string.Join(" | ", asset.Tags.Select(t => t.Value)),
            PictureUrl = $"{location}{asset.PictureUrl}",
            Publication = From(publication),
            Library = asset.LibraryId.Value,
            Definition = asset.AssetDefinitionId.Value,
            Template = asset.AssetTemplateId.Value,
        };
    }
}