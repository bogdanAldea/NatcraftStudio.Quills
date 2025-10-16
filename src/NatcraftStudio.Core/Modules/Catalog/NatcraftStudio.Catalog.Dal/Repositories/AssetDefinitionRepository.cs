using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Repositories;

namespace NatcraftStudio.Catalog.Dal.Repositories;

public class AssetDefinitionRepository : IAssetDefinitionRepository
{
    private readonly CatalogDbContext _context;

    public AssetDefinitionRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public IReadOnlyList<AssetDefinition> CreateAssetDefinitions(IReadOnlyList<AssetDefinition> assetDefinitions)
    {
        _context.AssetDefinitions.AddRange(assetDefinitions);
        return assetDefinitions;
    }
}