using NatcraftStudio.Library.Domain.Assets.Entities;

namespace NatcraftStudio.Library.Domain.Assets.Repositories;

public interface IAssetRepository
{
    Asset CreateAsset(Asset asset);
}