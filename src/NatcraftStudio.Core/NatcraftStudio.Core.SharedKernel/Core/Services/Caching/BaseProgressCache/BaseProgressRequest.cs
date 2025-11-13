namespace NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

public abstract record BaseProgressRequest
{
    public required string SessionId { get; init; }
    public required ProgressActionCode ActionCode { get; init; }
}