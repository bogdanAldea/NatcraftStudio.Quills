using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;

namespace NatcraftStudio.SharedKernel.Core.Services.FileProcessor;

public interface IFileProcessorService
{
    Stream ProcessFile(IApplicationFile file);
}