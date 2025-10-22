using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Templates.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Catalog.Dal.Contexts;

public class CatalogDbContext : CoreContext, ICatalogDbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
    : base(options) {}
    
    protected override string Schema => "CatalogDomain";
    
    public DbSet<Library> Libraries { get; set; }
    
    public DbSet<Asset> Assets { get; set; }
    
    public DbSet<AssetDefinition> AssetDefinitions { get; set; }
    public DbSet<AssetTemplate> AssetTemplates { get; set; }

    public DbSet<PropertyDefinition> PropertyDefinitions { get; set; }
}