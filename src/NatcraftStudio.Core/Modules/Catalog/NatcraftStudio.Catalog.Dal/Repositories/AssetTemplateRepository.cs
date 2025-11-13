using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Domain.Templates.Entities;
using NatcraftStudio.Catalog.Domain.Templates.Repositories;

namespace NatcraftStudio.Catalog.Dal.Repositories;

public class AssetTemplateRepository : IAssetTemplateRepository
{
    private readonly CatalogDbContext _context;

    public AssetTemplateRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public int CreateAssetTemplates(IReadOnlyCollection<AssetTemplate> assetTemplates)
    {
        _context.AssetTemplates.AddRange(assetTemplates);
        return assetTemplates.Count;
    }
}