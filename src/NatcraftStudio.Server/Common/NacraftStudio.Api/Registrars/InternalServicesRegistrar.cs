using Microsoft.Extensions.Options;
using NacraftStudio.Api.Services.JsonMapperService;
using NacraftStudio.Api.Services.UserSession;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Storages;
using NatcraftStudio.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NacraftStudio.Api.Registrars;

public static class InternalServicesConfiguration
{
    public static WebApplicationBuilder ConfigureInternalServices(this WebApplicationBuilder builder)
    {
        /*builder.Services.Configure<AzureStorageOptions>(builder.Configuration.GetSection("Storage:Azure"));*/
        builder.Services.Configure<LocalStorageOptions>(builder.Configuration.GetSection("Storage:Local"));
        
        builder.Services.AddScoped<IUserSessionService, UserSessionService>();

        builder.Services.AddScoped<IJsonMapperService, JsonMapperService>();
        
        builder.Services.AddScoped<IFileStorage>(sp =>
        {
            var env = sp.GetRequiredService<IHostEnvironment>();
            return new LocalFileStorage(sp.GetRequiredService<IOptions<LocalStorageOptions>>());
        });
        
        return builder;
    }
}