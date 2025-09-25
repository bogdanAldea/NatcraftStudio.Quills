using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Identity.Application.Converters;
using NatcraftStudio.Identity.Application.Features;
using NatcraftStudio.Identity.Application.Interfaces.Context;
using NatcraftStudio.Identity.Application.Interfaces.Converters;
using NatcraftStudio.Identity.Application.InternalContexts;
using NatcraftStudio.Identity.Dal.Context;
using NatcraftStudio.Identity.Endpoints;
using NatcraftStudio.Infrastructure.Internal.IdentityModule;

namespace NatcraftStudio.Identity.Integration.Registrars;

public static class IdentityModuleRegistration
{
    public static IServiceCollection RegisterIdentityModuleRegistration(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddInternalServices()
            .AddDbContexts(configuration)
            .AddIdentityConverters()
            .AddPublicApi();
        
        return services;
    }
    
    private static IServiceCollection AddInternalServices(this IServiceCollection services)
    {
        services.AddScoped<IIdentityDbContext, NatcraftIdentityDbContext>();

        services
            .AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(VerifyLoggedInUserCommand).Assembly);
            });

        services.AddFastEndpoints(config =>
        {
            config.Assemblies = [typeof(VerifyLoggedInUserEndpoint).Assembly];
        });
        
        return services;
    }

    private static IServiceCollection AddDbContexts(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NatcraftDbContext");

        services
            .AddDbContext<NatcraftIdentityDbContext>(config => config.UseSqlServer(connectionString));

        return services;
    }

    private static IServiceCollection AddIdentityConverters(this IServiceCollection services)
    {
        services.AddScoped<IIdentityConverter, IdentityConverter>();
        
        return services;
    }

    private static IServiceCollection AddPublicApi(this IServiceCollection services)
    {
        services.AddScoped<IIdentityInternalContext, IdentityInternalContext>();

        return services;
    }
}