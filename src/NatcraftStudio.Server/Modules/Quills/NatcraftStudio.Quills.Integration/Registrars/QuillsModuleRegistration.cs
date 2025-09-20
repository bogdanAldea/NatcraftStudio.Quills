using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Quills.Application.Converter;
using NatcraftStudio.Quills.Application.Features.Campaigns;
using NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Application.Interfaces.Converters;
using NatcraftStudio.Quills.Application.ProgressCaching;
using NatcraftStudio.Quills.Dal.Context;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Enums.Campaigns;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Integration.Registrars;

public static class QuillsModuleRegistration
{
    public static IServiceCollection AddQuillsModuleRegistration(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddInternalServices()
            .AddDbContexts(configuration)
            .AddConverters();
        
        return services;
    }
    
    private static IServiceCollection AddInternalServices(this IServiceCollection services)
    {
        services.AddScoped<IQuillsDbContext, QuillsDbContext>();

        services
            .AddScoped<BaseProgressCacheService<CampaignStepCode, CampaignProgressModel>,
                CampaignProgressCacheService>();

        services
            .AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(GetCampaignRequirementsQuery).Assembly);
            });
        
        return services;
    }

    private static IServiceCollection AddDbContexts(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NatcraftDbContext");

        services
            .AddDbContext<QuillsDbContext>(config => config.UseSqlServer(connectionString));

        return services;
    }

    private static IServiceCollection AddConverters(this IServiceCollection services)
    {
        services.AddScoped<IQuillsConverter, QuillsConverter>();
        
        return services;
    }
}