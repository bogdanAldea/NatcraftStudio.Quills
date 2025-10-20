using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;

public interface IFileStorageService
{
    public Task<BlobResult> PrepareBlob(IApplicationFile file, CancellationToken cancellationToken);
}