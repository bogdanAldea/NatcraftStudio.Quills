using NatcraftStudio.Core.Api.Services.JsonMapper;
using NatcraftStudio.Core.Api.Services.UserSession;
using NatcraftStudio.Core.Infrastructure.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.Api.Registrars;

public static class InternalServicesRegistrar
{
    public static WebApplicationBuilder ConfigureInternalServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<EventMessageMapper>();
        builder.Services.AddScoped<IUserSessionService, UserSessionService>();
        builder.Services.AddTransient<IJsonMapperService, JsonMapperService>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork<AbstractDbContext>>();
        builder.Services.AddScoped<IOutboxReader, OutboxReader>();
        builder.Services.AddScoped<IOutboxWriter, OutboxWriter>();
        
        return builder;
    }
}