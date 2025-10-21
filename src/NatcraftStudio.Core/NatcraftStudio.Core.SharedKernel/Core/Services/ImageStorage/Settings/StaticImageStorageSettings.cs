namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Settings;

public class StaticImageStorageSettings
{
    public string RootPath { get; set; } = "wwwroot/uploads"; 
    public string BaseUrl { get; set; } = "/uploads";

    public string Location { get; set; } = "https://localhost:7294";
}