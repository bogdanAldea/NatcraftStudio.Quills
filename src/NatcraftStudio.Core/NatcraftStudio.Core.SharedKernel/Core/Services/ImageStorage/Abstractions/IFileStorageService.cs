using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;

public interface IFileStorageService
{
    Task<BlobResult> PrepareBlob(IApplicationFile file, CancellationToken cancellationToken);
    string GetLocation();
}