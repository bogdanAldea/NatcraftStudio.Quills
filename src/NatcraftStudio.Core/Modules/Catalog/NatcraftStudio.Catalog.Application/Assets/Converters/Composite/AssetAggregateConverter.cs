using NatcraftStudio.Catalog.Application.Assets.Converters.Assets;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Assets.Converters.Composite;

public class AssetAggregateConverter : IAssetAggregateConverter
{
    private readonly IAssetConverter _assetConverter;

    public AssetAggregateConverter(IAssetConverter assetConverter)
    {
        _assetConverter = assetConverter;
    }

    public IntVerbose From(EnumVerbose<AssetPublicationCode> publication)
        => _assetConverter.From(publication);

    public AssetResponse From(Asset asset, string location)
        => _assetConverter.From(asset, location);
}