using System.Reflection;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.System.Application.__Common;
using NatcraftStudio.System.Application.Accounts.Converters;
using NatcraftStudio.System.Application.Accounts.Services;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Dal.Contexts;
using NatcraftStudio.System.Dal.Repositories;
using NatcraftStudio.System.Domain.Accounts.Repositories;
using NatcraftStudio.System.Endpoints.Accounts.Endpoints;

namespace NatcraftStudio.System.Integration;

public static class SystemDomainRegistrar
{
    public static IServiceCollection AddSystemDomain(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddConverters()
            .AddServices()
            .AddEndpoints();
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        
        return services;
    }
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IAccountRepository, AccountRepository>();
        
        return services;
    }

    private static IServiceCollection AddConverters(this IServiceCollection services)
    {
        services.AddScoped<IAccountConverter, AccountConverter>();
        
        return services;
    }
    
    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SystemDbContext");
        
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing ConnectionStrings:GameDbContext");
        
        services.AddDbContext<SystemDbContext>(opt => opt.UseSqlServer(connectionString));
        
        services.AddScoped<CoreContext>(sp => sp.GetRequiredService<SystemDbContext>());
        services.AddScoped<ISystemDbContext>(sp => sp.GetRequiredService<SystemDbContext>());
        services.AddScoped<ISystemUnitOfWork, SystemUnitOfWork>();
        
        return services;
    }

    private static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        services.AddFastEndpoints(config =>
        {
            config.Assemblies = new List<Assembly>() { typeof(CreateAccountEndpoint).Assembly };
        });
        
        return services;
    }
}