using Microsoft.Extensions.Caching.Memory;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Implementations;

public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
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
        _cache.Set(key, value, expiration ?? TimeSpan.FromHours(2));
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
}