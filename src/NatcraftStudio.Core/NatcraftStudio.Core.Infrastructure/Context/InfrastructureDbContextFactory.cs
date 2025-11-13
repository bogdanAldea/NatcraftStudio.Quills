using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NatcraftStudio.Core.Infrastructure.Context;

public class InfrastructureDbContextFactory : IDesignTimeDbContextFactory<InfrastructureDbContext>
{
    public InfrastructureDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();
        
        var connectionString = config.GetConnectionString("InfrastructureDbContext")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'CatalogDbContext' not found.");
        
        var options = new DbContextOptionsBuilder<InfrastructureDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new InfrastructureDbContext(options);
    }
}