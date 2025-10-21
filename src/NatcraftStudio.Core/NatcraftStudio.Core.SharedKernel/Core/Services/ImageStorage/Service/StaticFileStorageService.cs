using Microsoft.Extensions.Options;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Service;

public class StaticFileStorageService : IFileStorageService
{
    private readonly IOptions<StaticImageStorageSettings> _options;

    public StaticFileStorageService(IOptions<StaticImageStorageSettings> options)
    {
        _options = options;
    }

    public async Task<BlobResult> PrepareBlob(IApplicationFile file, CancellationToken cancellationToken)
    {
        var ms = new MemoryStream();
        await file.Stream.CopyToAsync(ms, cancellationToken);
        ms.Position = 0;


        var path = SanitizePath(file.FileName);
        var fullPath = Path.Combine(_options.Value.RootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        
        file.Stream.Position = 0;

        await using var fs = File.Create(fullPath);
        await file.Stream.CopyToAsync(fs, cancellationToken);
        
        var url = $"{_options.Value.BaseUrl.TrimEnd('/')}/{path.Replace("\\", "/")}";
        var size = new FileInfo(fullPath).Length;
        
        return new BlobResult
        {
            Path = path,
            Url = url,
            SizeBytes = size,
            ContentType = file.ContentType,
        };
    }
    
    public string GetLocation()
        => _options.Value.Location;
    
    private static string SanitizePath(string path)
        => path.Replace('\\', '/').TrimStart('/');
}