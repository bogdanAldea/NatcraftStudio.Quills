using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Story.Application.Interfaces.DbContexts;
using NatcraftStudio.Story.Dal.Contexts;

namespace NatcraftStudio.Story.Integration.Registrars;

public static class StoryModuleRegistration
{
    public static IServiceCollection AddStoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStoryDbContext(configuration);
        
        return services;
    }

    private static IServiceCollection AddStoryDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NatcraftDbContext");
        
        services
            .AddDbContext<StoryDbContext>(config => config.UseSqlServer(connectionString))
            .AddScoped<IStoryDbContext, StoryDbContext>();
        
        return services;
    }
}