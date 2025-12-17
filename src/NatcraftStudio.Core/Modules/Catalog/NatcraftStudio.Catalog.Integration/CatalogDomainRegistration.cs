using System.Reflection;
using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Application.Assets.Converters;
using NatcraftStudio.Catalog.Application.Assets.Converters.Assets;
using NatcraftStudio.Catalog.Application.Assets.Converters.Composite;
using NatcraftStudio.Catalog.Application.Assets.Services.ReadService;
using NatcraftStudio.Catalog.Application.Assets.Services.WriteService;
using NatcraftStudio.Catalog.Application.Assets.Validators;
using NatcraftStudio.Catalog.Application.Assets.Validators.Composite;
using NatcraftStudio.Catalog.Application.Libraries;
using NatcraftStudio.Catalog.Application.Libraries.Converters;
using NatcraftStudio.Catalog.Application.Libraries.Converters.Composite;
using NatcraftStudio.Catalog.Application.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Dal.Repositories;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Assets.Repositories;
using NatcraftStudio.Catalog.Domain.Definitions.Repositories;
using NatcraftStudio.Catalog.Domain.Libraries.Repositories;
using NatcraftStudio.Catalog.Domain.Templates.Repositories;
using NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using LibraryWriteService = NatcraftStudio.Catalog.Application.Libraries.Services.WriteService.LibraryWriteService;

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
            .AddValidators()
            .AddConverters()
            .AddEndpoints();
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ILibraryWriteService, LibraryWriteService>();
        services.AddScoped<ILibraryReadService, LibraryReadService>();

        services.AddScoped<IAssetWriteService, AssetWriteService>();
        services.AddScoped<IAssetReadService, AssetReadService>();
        
        return services;
    }

    private static IServiceCollection AddConverters(this IServiceCollection services)
    {
        services.AddScoped<ILibraryConverter, LibraryConverter>();
        services.AddScoped<IAssetConverter, AssetConverter>();

        services.AddScoped<IAssetAggregateConverter, AssetAggregateConverter>();
        services.AddScoped<ILibraryAggregateConverter, LibraryAggregateConverter>();
        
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

    private static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<AssetRequestValidator>();
        services.AddScoped<IAssetAggregateValidator, AssetAggregateValidator>();

        services.AddScoped<BaseValidator<AssetRequest>>(provider =>
            (BaseValidator<AssetRequest>)provider.GetRequiredService<IValidator<AssetRequest>>());
        
        services.AddScoped<BaseValidator<AssetId>>(provider =>
            (BaseValidator<AssetId>)provider.GetRequiredService<IValidator<AssetId>>());
        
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