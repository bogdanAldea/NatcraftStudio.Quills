namespace NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

public abstract record BaseProgressRequest
{
    public required string SessionId { get; init; }
    public required ProgressSaveAction Action { get; init; }
}