using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Library.Application.Feature.Libraries.CreateInitialLibrary;
using NatcraftStudio.Library.Application.Interfaces.Contexts;
using NatcraftStudio.Library.Dal.Contexts;
using NatcraftStudio.Library.Dal.Repositories;
using NatcraftStudio.Library.Domain.Definitions.Repositories;
using NatcraftStudio.Library.Domain.Libraries.Repositories;

namespace NatcraftStudio.Library.Integration;

public static class ModuleIntegration
{
    public static IServiceCollection AddLibraryModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDbContext(configuration)
            .AddServices()
            .AddMediatr();
        
        return services;
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<IAssetDefinitionRepository, AssetDefinitionRepository>();
        services.AddScoped<IPropertyDefinitionRepository, PropertyDefinitionRepository>();
        
        return services;
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("QuillsDbContext");
        services.AddDbContext<LibraryDbContext>(config => config.UseSqlServer(connectionString));

        services.AddScoped<ILibraryDbContext, LibraryDbContext>();
        services.AddScoped<AbstractDbContext, LibraryDbContext>();

        return services;
    }

    /*private static IServiceCollection AddFastEndpoints(this IServiceCollection services)
    {

        services.AddFastEndpoints(config =>
        {
            config.Assemblies = [typeof(SendInviteForCampaignEndpoint).Assembly];
        });

        return services;
    }*/

    private static IServiceCollection AddMediatr(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(CreateInitialLibraryCommand).Assembly);
        });
        
        return services;
    }

}