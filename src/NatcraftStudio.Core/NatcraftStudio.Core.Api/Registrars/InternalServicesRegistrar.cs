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
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Settings;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.Api.Registrars;

public static class InternalServicesRegistrar
{
    public static WebApplicationBuilder ConfigureInternalServices(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<StaticImageStorageSettings>(
            builder.Configuration.GetSection("FileStorageConfig:FileStorageSettings"));
        
        builder.Services.AddScoped<IOutboxReader, OutboxReader>();
        builder.Services.AddScoped<IOutboxWriter, OutboxWriter>();
        builder.Services.AddScoped<IUserSessionService, UserSessionService>();
        builder.Services.AddTransient<IJsonMapperService, JsonMapperService>();
        builder.Services.AddScoped<IFileStorageService, StaticFileStorageService>();
        builder.Services.AddScoped<EventMessageMapper>();
        
        builder.Services.AddDbContext<InfrastructureDbContext>(options => 
            options.UseSqlServer(builder.Configuration.GetConnectionString("InfrastructureDbContext"))
        );
        
        builder.Services.AddScoped<IInfrastructureDbContext>(sp => sp.GetRequiredService<InfrastructureDbContext>());

        builder.Services.AddScoped<IInfrastructureUnitOfWork, InfrastructureUnitOfWork>();

        builder.Services.AddHostedService<OutboxPublisher>();
        
        return builder;
    }
}