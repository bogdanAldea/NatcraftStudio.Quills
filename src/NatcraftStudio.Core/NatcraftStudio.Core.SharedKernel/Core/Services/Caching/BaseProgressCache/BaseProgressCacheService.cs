using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.Interfaces;
using NatcraftStudio.Core.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

public abstract class BaseProgressCacheService<TStepCode, TModel> where TModel : BaseProgressModel<TStepCode> where TStepCode : Enum
{
    private readonly IJsonMapperService _jsonMapperService;
    private readonly ICacheService _cache;
    private readonly IUserSessionService _userSessionService;
    private readonly int _sessionExpirationHours = 2;

    protected BaseProgressCacheService(
        IJsonMapperService jsonMapperService, 
        IUserSessionService uSerSessionService, 
        ICacheService cache)
    {
        _jsonMapperService = jsonMapperService;
        _cache = cache;
        _userSessionService = uSerSessionService;
    }

    protected abstract CachingResourceCode ResourceCode { get; }

    public async Task<TModel> StartAsync(TModel progress)
    {
        return await SetAsync(progress);
    }

    public async Task<TModel?> GetAsync()
    {
        var key = GetSessionKey();
        Console.WriteLine($"Key at Get: {key}");
        var progress = await _cache.GetStringAsync(key);
        
        return string.IsNullOrEmpty(progress) ? null : 
            _jsonMapperService.Deserialize<TModel>(progress);
    }

    public async Task<TModel> SetAsync(TModel progress)
    {
        var serializedProgress = _jsonMapperService.Serialize(progress);
        var key = GetSessionKey();
        Console.WriteLine($"Key at Set: {key}");
        await _cache.SetStringAsync(key, serializedProgress, TimeSpan.FromHours(_sessionExpirationHours));
        return progress;
    }

    public async Task ClearAsync()
    {
        var key = GetSessionKey();
        await _cache.RemoveAsync(key);
    }

    private string GetSessionKey()
    {
        var login = _userSessionService.GetLogInIdentity();
        return $"session:{login}:{ResourceCode}";
    }
}