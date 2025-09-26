using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Implementations;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;

namespace NatcraftStudio.Core.Api.Registrars;

public static class CachingRegistrar
{
    public static WebApplicationBuilder ConfigureCaching(this WebApplicationBuilder builder)
    {
        if (builder.Environment.IsProduction())
            RegisterRedisCaching(builder);

        else
            RegisterMemoryCaching(builder);

        return builder;
    }

    private static void RegisterRedisCaching(WebApplicationBuilder builder)
    {
        /*builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = builder.Configuration.GetConnectionString("Redis");
        });*/
    }

    private static void RegisterMemoryCaching(WebApplicationBuilder builder)
    {
        builder.Services.AddMemoryCache();
        builder.Services.AddSingleton<ICacheService, InMemoryCacheService>();
    }
}