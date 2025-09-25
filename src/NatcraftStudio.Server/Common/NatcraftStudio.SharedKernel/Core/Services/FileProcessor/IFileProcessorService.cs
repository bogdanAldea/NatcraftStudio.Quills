namespace NatcraftStudio.SharedKernel.Core.Services.FileProcessor;

public interface IFileProcessorService
{
    Stream ProcessFile(IApplicationFile file);
}