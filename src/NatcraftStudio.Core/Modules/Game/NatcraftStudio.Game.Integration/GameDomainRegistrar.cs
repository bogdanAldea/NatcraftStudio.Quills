using System.Reflection;
using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Caching;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.__Common.Events;
using NatcraftStudio.Game.Application.Campaigns.Converters;
using NatcraftStudio.Game.Application.Campaigns.Services;
using NatcraftStudio.Game.Application.Campaigns.Validators;
using NatcraftStudio.Game.Application.Campaigns.Validators.Composite;
using NatcraftStudio.Game.Application.Players.Services;
using NatcraftStudio.Game.Application.Stories.Services;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Contracts.Players.Services;
using NatcraftStudio.Game.Contracts.Stories.Services;
using NatcraftStudio.Game.Dal.Contexts;
using NatcraftStudio.Game.Dal.Repositories;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Enums;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;
using NatcraftStudio.Game.Domain.Stories.Repositories;
using NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.InviteEndpoints;

namespace NatcraftStudio.Game.Integration;

public static class GameDomainRegistrar
{
    public static IServiceCollection AddGameDomain(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddConverters()
            .AddServices()
            .AddValidators()
            .AddFastEndpoints();
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<IStoryService, StoryService>();
        
        services.AddScoped<IEventMapperRegistrar, GameEventMapperRegistrar>();
        services.AddScoped<
            BaseProgressCacheService<CampaignCreationStepCode, CampaignProgressModel>,
            CampaignProgressCacheService
        >();
        
        return services;
    } 
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IStoryRepository, StoryRepository>();
        
        return services;
    }

    private static IServiceCollection AddConverters(this IServiceCollection services)
    {
        services.AddScoped<ICampaignConverter, CampaignConverter>();
        
        return services;
    }

    private static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CampaignIdValidator>();
        
        services.AddScoped<ICampaignAggregateValidator, CampaignAggregateValidator>();
        
        services.AddScoped<BaseValidator<CampaignId>>(sp =>
            (BaseValidator<CampaignId>)sp.GetRequiredService<IValidator<CampaignId>>());
        services.AddScoped<BaseValidator<InviteId>>(sp =>
            (BaseValidator<InviteId>)sp.GetRequiredService<IValidator<InviteId>>());
        services.AddScoped<BaseValidator<InviteStatusRequest>>(sp =>
            (BaseValidator<InviteStatusRequest>)sp.GetRequiredService<IValidator<InviteStatusRequest>>());
        services.AddScoped<BaseValidator<NewInviteRequest>>(sp =>
            (BaseValidator<NewInviteRequest>)sp.GetRequiredService<IValidator<NewInviteRequest>>());
        services.AddScoped<BaseValidator<CampaignActivityRequest>>(sp =>
            (BaseValidator<CampaignActivityRequest>)sp.GetRequiredService<IValidator<CampaignActivityRequest>>());
        
        return services;
    }
    
    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("NatcraftDbContext");
        services.AddDbContext<GameDbContext>((sp, opt) =>
        {
            opt.UseSqlServer(connectionString);
        });
        
        services.AddScoped<GameDbContext>(sp =>
            new GameDbContext(
                sp.GetRequiredService<DbContextOptions<GameDbContext>>(),
                sp.GetRequiredService<IOutboxWriter>()));
        
        services.AddScoped<AbstractDbContext>(sp => sp.GetRequiredService<GameDbContext>());
        services.AddScoped<IGameDbContext>(sp => sp.GetRequiredService<GameDbContext>());

        services.AddScoped<UnitOfWork<IGameDbContext>, GameUnitOfWork>();
        
        return services;
    } 
    
    private static IServiceCollection AddFastEndpoints(this IServiceCollection services)
    {

        services.AddFastEndpoints(config =>
        {
            config.Assemblies = new List<Assembly>() { typeof(SendInviteForCampaignEndpoint).Assembly };
        });

        return services;
    }
}