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
}