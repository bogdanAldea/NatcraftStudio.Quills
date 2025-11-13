using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Service
{
    public class StaticFileStorageService : IFileStorageService
    {
        private readonly IOptions<StaticImageStorageSettings> _options;

        public StaticFileStorageService(IOptions<StaticImageStorageSettings> options)
        {
            _options = options;
        }

        public async Task<BlobResult> PrepareBlob(IApplicationFile file, CancellationToken cancellationToken)
        {
            if (file?.Stream == null)
                throw new ArgumentNullException(nameof(file));

            // Normalize filename to be URL-friendly (spaces -> "-", strip weird chars)
            var fileName = MakeUrlFriendlyFileName(file.FileName);   // e.g. "kaedvar-test.jpg"

            // Physical location: e.g. "wwwroot/uploads/kaedvar-test.jpg"
            var rootPath = _options.Value.RootPath;                  // usually "wwwroot/uploads"
            var fullPath = Path.Combine(rootPath, fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            if (file.Stream.CanSeek) file.Stream.Position = 0;
            await using (var fs = File.Create(fullPath))
                await file.Stream.CopyToAsync(fs, cancellationToken);

            var size = new FileInfo(fullPath).Length;

            // Root-relative public URL (NO domain): "/uploads/kaedvar-test.jpg"
            var url = BuildRootRelativeUrl(fileName);

            return new BlobResult
            {
                Path = fileName,            // relative to uploads root
                Url = url,                  // "/uploads/kaedvar-test.jpg"
                SizeBytes = size,
                ContentType = file.ContentType
            };
        }

        public string GetLocation() => _options.Value.Location;

        // ----------------- helpers -----------------

        private static string MakeUrlFriendlyFileName(string original)
        {
            if (string.IsNullOrWhiteSpace(original))
                return "file";

            var name = Path.GetFileNameWithoutExtension(original);
            var ext  = Path.GetExtension(original).ToLowerInvariant();

            var safeName = new string(name
                .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-')
                .ToArray())
                .Trim('-');

            while (safeName.Contains("--"))
                safeName = safeName.Replace("--", "-");

            if (string.IsNullOrWhiteSpace(safeName))
                safeName = "file";

            return $"{safeName}{ext}";
        }

        private string BuildRootRelativeUrl(string fileName)
        {
            // BaseUrl can be "/uploads" or "uploads" -> normalize to "uploads"
            var baseUrl = _options.Value.BaseUrl?.Trim('/') ?? "uploads";
            return $"/{baseUrl}/{fileName}";
        }
    }
}
