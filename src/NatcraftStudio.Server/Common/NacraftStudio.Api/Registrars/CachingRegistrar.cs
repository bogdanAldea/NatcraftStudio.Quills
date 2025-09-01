using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NacraftStudio.Api.Registrars;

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