using Microsoft.Extensions.Caching.Memory;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;

public interface ICacheService
{
    Task<string?> GetStringAsync(string key);
    Task SetStringAsync(string key, string value, TimeSpan? expiration = null);
    Task RemoveAsync(string key);
}