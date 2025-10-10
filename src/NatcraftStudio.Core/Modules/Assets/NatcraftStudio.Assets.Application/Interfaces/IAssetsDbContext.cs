using NatcraftStudio.Assets.Domain;
using NatcraftStudio.Assets.Domain.Assets.Entities;
using NatcraftStudio.Assets.Domain.Common;

namespace NatcraftStudio.Assets.Application.Interfaces;

public interface IAssetsDbContext
{
    Task<AssetId> CreateAssetAsync(Asset asset, CancellationToken cancellationToken);
    
    Task CommitSaveAsync(CancellationToken cancellationToken);
}