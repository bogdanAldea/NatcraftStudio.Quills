using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.Api.Services.Jobs;
using NatcraftStudio.Core.Api.Services.JsonMapper;
using NatcraftStudio.Core.Api.Services.UserSession;
using NatcraftStudio.Core.Infrastructure.Context;
using NatcraftStudio.Core.Infrastructure.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Service;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Dal.Contexts;

namespace NatcraftStudio.Core.Api.Registrars;

public static class InternalServicesRegistrar
{
    public static WebApplicationBuilder ConfigureInternalServices(this WebApplicationBuilder builder)
    {
        builder.Configuration.GetConnectionString("NatcraftDbContext");
        
        builder.Services.AddDbContext<InfrastructureDbContext>((sp, opt) =>
        {
            opt.UseSqlServer(builder.Configuration.GetConnectionString("NatcraftDbContext"));
        });
        
        builder.Services.AddScoped<IInfrastructureDbContext, InfrastructureDbContext>();
        builder.Services.AddScoped<IUserSessionService, UserSessionService>();
        builder.Services.AddTransient<IJsonMapperService, JsonMapperService>();
        builder.Services.AddScoped<IImageStorageService, StaticImageStorageService>();
        builder.Services.AddScoped<IOutboxReader, OutboxReader>();
        builder.Services.AddScoped<IOutboxWriter, OutboxWriter>();
        builder.Services.AddScoped<EventMessageMapper>();
        builder.Services.AddScoped<UnitOfWork<IInfrastructureDbContext>, InfrastructureUnitOfWork>();

        builder.Services.AddHostedService<OutboxPublisher>();
        
        return builder;
    }
}