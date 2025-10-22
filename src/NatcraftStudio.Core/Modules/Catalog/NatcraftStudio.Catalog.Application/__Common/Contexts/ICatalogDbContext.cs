using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Templates.Entities;

namespace NatcraftStudio.Catalog.Application.__Common.Contexts;

public interface ICatalogDbContext
{ 
    public DbSet<Library> Libraries { get; set; }

    public DbSet<Asset> Assets { get; set; }

    public DbSet<AssetDefinition> AssetDefinitions { get; set; }

    public DbSet<AssetTemplate> AssetTemplates { get; set; }

    public DbSet<PropertyDefinition> PropertyDefinitions { get; set; }
}