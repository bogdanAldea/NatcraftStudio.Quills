using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Catalog.Dal.Contexts;

public class CatalogDbContext : AbstractDbContext, ICatalogDbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
    : base(options) {}
    
    protected override string Schema => "CatalogDomain";
    
    public DbSet<Library> Libraries { get; init; }
    
    public DbSet<Asset> Assets { get; init; }
    
    public DbSet<AssetDefinition> AssetDefinitions { get; init; }
    
    public DbSet<PropertyDefinition> PropertyDefinitions { get; init; }
}