using Microsoft.Extensions.Options;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Storages;

public class LocalFileStorage : IFileStorage
{
    private readonly LocalStorageOptions _options;

    public LocalFileStorage(IOptions<LocalStorageOptions> opts)
        => _options = opts.Value;

    public PreparedBlob Prepare(Stream content, string fileName, string contentType)
    {
        var stream = new MemoryStream();
        content.CopyTo(stream);
        stream.Position = 0;

        return new PreparedBlob
        {
            Path = SanitizePath(fileName),
            FileName = Path.GetFileName(fileName),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            Stream = stream
        };
    }

    public async Task<BlobResult> CommitAsync(PreparedBlob blob, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_options.RootPath, blob.Path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        blob.Stream.Position = 0;
        
        await using (var fs = File.Create(fullPath))
            await blob.Stream.CopyToAsync(fs, ct);

        var url = $"{_options.BaseUrl.TrimEnd('/')}/{blob.Path.Replace("\\", "/")}";
        var size = new FileInfo(fullPath).Length;

        return new BlobResult
        {
            Path = blob.Path,
            Url = url,
            SizeBytes = size,
            ContentType = blob.ContentType,
            Location = _options.Location
        };
    }

    public Task DeleteAsync(string path, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_options.RootPath, SanitizePath(path));
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<string> GetUrlAsync(string path, CancellationToken ct = default)
        => Task.FromResult($"{_options.BaseUrl.TrimEnd('/')}/{SanitizePath(path)}");

    private static string SanitizePath(string path)
        => path.Replace('\\', '/').TrimStart('/');
}