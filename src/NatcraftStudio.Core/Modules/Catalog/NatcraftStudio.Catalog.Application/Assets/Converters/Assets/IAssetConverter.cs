using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Assets.Converters.Assets;

public interface IAssetConverter
{
    IntVerbose From(EnumVerbose<AssetPublicationCode> publication);

    AssetResponse From(Asset asset, string location);
}