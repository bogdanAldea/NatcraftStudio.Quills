using System.Reflection;
using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.__Common.Events;
using NatcraftStudio.Game.Application.Campaigns.Converters;
using NatcraftStudio.Game.Application.Campaigns.Converters.CampaignConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.GameDomainConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.InviteConverter;
using NatcraftStudio.Game.Application.Campaigns.Converters.MemberConverter;
using NatcraftStudio.Game.Application.Campaigns.Services;
using NatcraftStudio.Game.Application.Campaigns.Services.ReadService;
using NatcraftStudio.Game.Application.Campaigns.Services.WriteService;
using NatcraftStudio.Game.Application.Campaigns.Validators;
using NatcraftStudio.Game.Application.Campaigns.Validators.Composite;
using NatcraftStudio.Game.Application.Players.Services;
using NatcraftStudio.Game.Application.Players.Services.ReadService;
using NatcraftStudio.Game.Application.Players.Services.WriteService;
using NatcraftStudio.Game.Application.Stories.Services;
using NatcraftStudio.Game.Application.Stories.Services.ReadService;
using NatcraftStudio.Game.Application.Stories.Services.WriteService;
using NatcraftStudio.Game.Contracts.Campaigns.Dtos;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Contracts.Players.Services;
using NatcraftStudio.Game.Contracts.Stories.Services;
using NatcraftStudio.Game.Dal.Contexts;
using NatcraftStudio.Game.Dal.Repositories;
using NatcraftStudio.Game.Domain.__Common.Identifiers;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;
using NatcraftStudio.Game.Domain.Stories.Repositories;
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
        services.AddScoped<ICampaignWriteService, CampaignWriteService>();
        services.AddScoped<ICampaignReadService, CampaignReadService>();

        services.AddScoped<IPlayerWriteService, PlayerWriteService>();
        services.AddScoped<IPlayerReadService, PlayerReadService>();

        services.AddScoped<IStoryWriteService, StoryWriteService>();
        services.AddScoped<IStoryReadService, StoryReadService>();
        
        services.AddScoped<IEventMapperRegistrar, GameEventMapperRegistrar>();
        
        return services;
    } 
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICampaignAggregateRepository, CampaignAggregateRepository>();
        services.AddScoped<IPlayerAggregateRepository, PlayerAggregateRepository>();
        services.AddScoped<IStoryRepository, StoryRepository>();
        
        return services;
    }

    private static IServiceCollection AddConverters(this IServiceCollection services)
    {
        services.AddScoped<ICampaignConverter, CampaignConverter>();
        services.AddScoped<IInviteConverter, InviteConverter>();
        services.AddScoped<IMemberConverter, MemberConverter>();
        services.AddScoped<ICampaignAggregateConverter, CampaignAggregateConverter>();
        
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
        
        services.AddScoped<BaseValidator<CampaignRequest>>(sp =>
            (BaseValidator<CampaignRequest>)sp.GetRequiredService<IValidator<CampaignRequest>>());
        
        return services;
    }
    
    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GameDbContext");
        
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing ConnectionStrings:GameDbContext");
        
        services.AddDbContext<GameDbContext>(opt => opt.UseSqlServer(connectionString));
        
        services.AddScoped<CoreContext>(sp => sp.GetRequiredService<GameDbContext>());
        services.AddScoped<IGameDbContext>(sp => sp.GetRequiredService<GameDbContext>());
        services.AddScoped<IGameUnitOfWork, GameUnitOfWork>();
        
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