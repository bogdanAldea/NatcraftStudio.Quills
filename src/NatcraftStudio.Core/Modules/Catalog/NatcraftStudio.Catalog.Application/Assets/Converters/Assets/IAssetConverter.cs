using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Assets.Converters;

public interface IAssetConverter
{
    IntVerbose From(EnumVerbose<AssetPublicationCode> publication);
}