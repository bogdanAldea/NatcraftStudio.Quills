using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Catalog.Dal.Contexts;

public class CatalogDbContextFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseSqlServer("CatalogDbContext")
            .Options;
        return new CatalogDbContext(options);
    }
}