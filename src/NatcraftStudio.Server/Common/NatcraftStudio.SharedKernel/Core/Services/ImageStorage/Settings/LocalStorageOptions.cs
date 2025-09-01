namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;

public sealed class LocalStorageOptions
{
    public string RootPath { get; set; } = "wwwroot/uploads"; 
    public string BaseUrl { get; set; } = "/uploads";         
}