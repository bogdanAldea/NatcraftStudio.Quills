using NatcraftStudio.Catalog.Domain.Assets.Entities;

namespace NatcraftStudio.Catalog.Domain.Assets.Repositories;

public interface IAssetRepository
{
    Asset CreateAsset(Asset asset);
}