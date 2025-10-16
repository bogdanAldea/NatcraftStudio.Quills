using System.Reflection;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Application.Invites;
using NatcraftStudio.Game.Contracts.Invites.Services;
using NatcraftStudio.Game.Dal.Contexts;
using NatcraftStudio.Game.Dal.Repositories;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;
using NatcraftStudio.Game.Domain.Invites.Repositories;
using NatcraftStudio.Game.Domain.Players.Repositories;
using NatcraftStudio.Game.Domain.Stories.Repositories;
using NatcraftStudio.Game.Endpoints.Invites.Endpoints;

namespace NatcraftStudio.Game.Integration;

public static class GameModuleRegistrar
{
    public static IServiceCollection AddGameModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddDbContext(configuration)
            .AddRepositories()
            .AddServices()
            .AddFastEndpoints();
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IInvitesService, InviteService>();
        
        return services;
    } 
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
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
        var connectionString = configuration.GetConnectionString("NatcraftDbContext");
        services.AddDbContext<GameDbContext>(config => config.UseSqlServer(connectionString));

        services.AddScoped<IGameDbContext>(sp => sp.GetRequiredService<GameDbContext>());
        services.AddScoped<AbstractDbContext>(sp => sp.GetRequiredService<GameDbContext>());
        services.AddScoped<IUnitOfWork>(sp =>
            new UnitOfWork<GameDbContext>(sp.GetRequiredService<GameDbContext>()));
        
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