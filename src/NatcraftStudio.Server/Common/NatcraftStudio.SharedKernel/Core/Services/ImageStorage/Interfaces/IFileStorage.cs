using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;

namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;

public interface IFileStorage
{
    PreparedBlob Prepare(Stream content, string fileName, string contentType);

    Task<BlobResult> CommitAsync(PreparedBlob blob, CancellationToken ct = default);

    Task DeleteAsync(string path, CancellationToken ct = default);

    Task<string> GetUrlAsync(string path, CancellationToken ct = default);
}
