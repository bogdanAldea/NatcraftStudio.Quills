using NatcraftStudio.Core.SharedKernel.Core.EventMessageMapper;

namespace NatcraftStudio.Core.Api.Registrars;

public static class InternalServicesRegistrar
{
    public static WebApplicationBuilder ConfigureInternalServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<EventDispatcher>();
        return builder;
    }
}