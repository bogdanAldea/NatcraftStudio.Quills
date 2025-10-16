using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Domain.Assets.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;

namespace NatcraftStudio.Catalog.Application.__Common.Contexts;

public interface ICatalogDbContext
{ 
    public DbSet<Library> Libraries { get; init; }

    public DbSet<Asset> Assets { get; init; }

    public DbSet<AssetDefinition> AssetDefinitions { get; init; }

    public DbSet<PropertyDefinition> PropertyDefinitions { get; init; }
}