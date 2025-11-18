using System.Reflection;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Application.Libraries;
using NatcraftStudio.Catalog.Application.Libraries.Converters;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Dal.Repositories;
using NatcraftStudio.Catalog.Domain.Assets.Repositories;
using NatcraftStudio.Catalog.Domain.Definitions.Repositories;
using NatcraftStudio.Catalog.Domain.Libraries.Repositories;
using NatcraftStudio.Catalog.Domain.Templates.Repositories;
using NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Catalog.Integration;

public static class CatalogDomainRegistration
{
    public static IServiceCollection AddCatalogDomain(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddServices()
            .AddEndpoints();
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<ILibraryConverter, LibraryConverter>();
        
        return services;
    } 
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssetDefinitionRepository, AssetDefinitionRepository>();
        services.AddScoped<IAssetTemplateRepository, AssetTemplateRepository>();
        
        return services;
    } 
    
    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CatalogDbContext");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing ConnectionStrings:CatalogDbContext");
        
        services.AddDbContext<CatalogDbContext>(options => 
            options.UseSqlServer(connectionString));

        services.AddScoped<CoreContext>(sp => sp.GetRequiredService<CatalogDbContext>());
        services.AddScoped<ICatalogDbContext>(sp => sp.GetRequiredService<CatalogDbContext>());
        services.AddScoped<ICatalogUnitOfWork, CatalogUnitOfWork>();
        
        return services;
    } 
    
    private static IServiceCollection AddEndpoints(this IServiceCollection services)
    {

        services.AddFastEndpoints(config =>
        {
            config.Assemblies = new List<Assembly>() { typeof(CreateLibraryEndpoint).Assembly };
        });

        return services;
    }
}