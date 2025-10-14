using Microsoft.Extensions.Options;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Quills.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Service;

public class StaticImageStorageService : IImageStorageService
{
    private readonly IOptions<StaticImageStorageSettings> _options;
    private readonly string _location;

    public StaticImageStorageService(IOptions<StaticImageStorageSettings> options)
    {
        _options = options;
        _location = $"{_options.Value.Location}/QuillsImages";
    }

    public BlobResult PrepareBlob(Stream content, string imageName)
    {
        Directory.CreateDirectory(_options.Value.FolderPath);
        var filePath = Path.Combine(_options.Value.FolderPath, imageName);

        using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        content.CopyTo(fileStream);
        
        var result = new BlobResult
        {
            Path = filePath,
            Url = imageName,
        };
        
        return result;
    }
}