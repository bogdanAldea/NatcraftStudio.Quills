namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;

public sealed class LocalStorageOptions
{
    public string RootPath { get; init; } = null!;
    public string BaseUrl { get; init; } = null!;
    public string Location { get; init; } = null!;
}