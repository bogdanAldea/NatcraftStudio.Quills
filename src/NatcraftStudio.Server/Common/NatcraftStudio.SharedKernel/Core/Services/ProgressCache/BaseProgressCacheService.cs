using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Services.JsonMapper;
using NatcraftStudio.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

public abstract class BaseProgressCacheService<TStepCode, TModel> where TModel : BaseProgressModel<TStepCode> where TStepCode : Enum
{
    private readonly IJsonMapperService _jsonMapperService;
    private readonly ICacheService _cache;
    private readonly string _userLoginId;
    private readonly int _sessionExpirationHours = 2;

    protected BaseProgressCacheService(
        IJsonMapperService jsonMapperService, 
        IUserSessionService uSerSessionService, 
        ICacheService cache)
    {
        _jsonMapperService = jsonMapperService;
        _cache = cache;
        _userLoginId = uSerSessionService.GetLogInIdentity();
    }

    protected abstract ResourceCode ResourceCode { get; }

    public async Task<TModel> StartAsync(TModel progress)
    {
        return await SetAsync(progress);
    }

    public async Task<TModel?> GetAsync()
    {
        var key = GetSessionKey();
        var progress = await _cache.GetStringAsync(key);
        
        return string.IsNullOrEmpty(progress) ? null : 
            _jsonMapperService.Deserialize<TModel>(progress);
    }

    public async Task<TModel> SetAsync(TModel progress)
    {
        var serializedProgress = _jsonMapperService.Serialize(progress);
        var key = GetSessionKey();
        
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
        return $"session:{_userLoginId}:{ResourceCode}";
    }
}