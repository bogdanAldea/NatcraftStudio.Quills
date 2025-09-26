using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

public abstract record BaseProgressRequest
{
    public required string SessionId { get; init; }
    public required ProgressActionCode ActionCode { get; init; }
}