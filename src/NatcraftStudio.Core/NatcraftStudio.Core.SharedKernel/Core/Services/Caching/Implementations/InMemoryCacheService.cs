using Microsoft.Extensions.Caching.Memory;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Implementations;

public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
        Console.WriteLine($"[Cache Ctor] pid={Environment.ProcessId} cacheHash={_cache.GetHashCode()} svcHash={GetHashCode()}");
    }

    public Task<string?> GetStringAsync(string key)
    {
        return Task.FromResult(
            _cache.TryGetValue(key, out var value)
                ? value as string
                : null
        );
    }

    public Task SetStringAsync(string key, string value, TimeSpan? expiration = null)
    {
        var ttl = expiration ?? TimeSpan.FromHours(2);
        _cache.Set(key, value, expiration ?? TimeSpan.FromHours(2));
        Console.WriteLine($"[Cache SET] pid={Environment.ProcessId} key='{key}' ttl={ttl} cacheHash={_cache.GetHashCode()} svcHash={GetHashCode()}");
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        Console.WriteLine($"[Cache DEL] pid={Environment.ProcessId} key='{key}' cacheHash={_cache.GetHashCode()} svcHash={GetHashCode()}");
        return Task.CompletedTask;
    }
}