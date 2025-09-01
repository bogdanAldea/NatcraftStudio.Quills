using Microsoft.Extensions.Options;
using NacraftStudio.Api.Services.ImageStorage;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Storages;

public class LocalFileStorage : IFileStorage
{
    private readonly LocalStorageOptions _opts;

    public LocalFileStorage(IOptions<LocalStorageOptions> opts)
        => _opts = opts.Value;

    public PreparedBlob Prepare(Stream content, string fileName, string contentType)
    {
        var ms = new MemoryStream();
        content.CopyTo(ms);
        ms.Position = 0;

        return new PreparedBlob
        {
            Path = SanitizePath(fileName),
            FileName = Path.GetFileName(fileName),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            Content = ms
        };
    }

    public async Task<BlobResult> CommitAsync(PreparedBlob blob, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_opts.RootPath, blob.Path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        blob.Content.Position = 0;
        
        await using (var fs = File.Create(fullPath))
            await blob.Content.CopyToAsync(fs, ct);

        var url = $"{_opts.BaseUrl.TrimEnd('/')}/{blob.Path.Replace("\\", "/")}";
        var size = new FileInfo(fullPath).Length;

        return new BlobResult
        {
            Path = blob.Path,
            Url = url,
            SizeBytes = size,
            ContentType = blob.ContentType,
        };
    }

    public Task DeleteAsync(string path, CancellationToken ct = default)
    {
        var fullPath = Path.Combine(_opts.RootPath, SanitizePath(path));
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<string> GetUrlAsync(string path, CancellationToken ct = default)
        => Task.FromResult($"{_opts.BaseUrl.TrimEnd('/')}/{SanitizePath(path)}");

    private static string SanitizePath(string path)
        => path.Replace('\\', '/').TrimStart('/');
}