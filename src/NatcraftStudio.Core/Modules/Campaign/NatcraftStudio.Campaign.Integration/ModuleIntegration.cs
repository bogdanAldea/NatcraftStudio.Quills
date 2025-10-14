using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Campaign.Application.Caching;
using NatcraftStudio.Campaign.Application.Converters.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Invites.SendInviteForCampaign;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Dal.Contexts;
using NatcraftStudio.Campaign.Dal.Repositories;
using NatcraftStudio.Campaign.Domain.Campaigns.Enums;
using NatcraftStudio.Campaign.Domain.Campaigns.Repositories;
using NatcraftStudio.Campaign.Domain.Invites.Repositories;
using NatcraftStudio.Campaign.Domain.Players.Repositories;
using NatcraftStudio.Campaign.Domain.Stories.Repositories;
using NatcraftStudio.Campaign.Endpoints.Invites.Endpoints;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Campaign.Integration;

public static class ModuleIntegration
{
    public static IServiceCollection AddCampaignModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDbContext(configuration)
            .AddServices()
            .AddFastEndpoints()
            .AddMediatr();
        
        return services;
    }
    
    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICampaignConverter, CampaignConverter>();
        services.AddScoped<BaseProgressCacheService<CreationStepCode, CampaignProgressModel>, CampaignProgressCacheService>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IInviteRepository, InviteRepository>();
        services.AddScoped<IStoryRepository, StoryRepository>();
        
        return services;
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("QuillsDbContext");
        services.AddDbContext<CampaignDbContext>(config => config.UseSqlServer(connectionString));

        services.AddScoped<ICampaignDbContext, CampaignDbContext>();
        services.AddScoped<AbstractDbContext, CampaignDbContext>();

        return services;
    }

    private static IServiceCollection AddFastEndpoints(this IServiceCollection services)
    {

        services.AddFastEndpoints(config =>
        {
            config.Assemblies = [typeof(SendInviteForCampaignEndpoint).Assembly];
        });

        return services;
    }

    private static IServiceCollection AddMediatr(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(SendInviteForCampaignCommand).Assembly);
        });
        
        return services;
    }

}