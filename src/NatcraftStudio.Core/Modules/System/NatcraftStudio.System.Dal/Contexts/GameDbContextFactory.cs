using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NatcraftStudio.System.Dal.Contexts;

public class SystemDbContextFactory : IDesignTimeDbContextFactory<SystemDbContext>
{
    public SystemDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();
        
        var connectionString = config.GetConnectionString("SystemDbContext")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'SystemDbContext' not found.");
        
        var options = new DbContextOptionsBuilder<SystemDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new SystemDbContext(options);
    }
}