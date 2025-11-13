using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Game.Dal.Contexts;

public class GameDbContextFactory : IDesignTimeDbContextFactory<GameDbContext>
{
    public GameDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();
        
        var connectionString = config.GetConnectionString("CatalogDbContext")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'CatalogDbContext' not found.");
        
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new GameDbContext(options);
    }
}