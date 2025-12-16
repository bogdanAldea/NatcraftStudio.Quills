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
}