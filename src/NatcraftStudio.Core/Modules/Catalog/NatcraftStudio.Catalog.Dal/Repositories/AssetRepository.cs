using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Assets.Repositories;

namespace NatcraftStudio.Catalog.Dal.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly CatalogDbContext _context;

    public AssetRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Asset CreateAsset(Asset asset)
    {
        var result = _context.Assets.Add(asset);
        return result.Entity;
    }

    public Asset UpdateAsset(Asset asset)
    {
        var result = _context.Assets.Update(asset);
        return result.Entity;
    }
}