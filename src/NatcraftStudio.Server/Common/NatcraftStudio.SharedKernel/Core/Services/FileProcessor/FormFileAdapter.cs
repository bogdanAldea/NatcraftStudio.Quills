using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;

namespace NatcraftStudio.SharedKernel.Core.Services.FileProcessor;

public class FormFileAdapter : IApplicationFile
{
    public required string FileName { get; init; }
    public string ContentType { get; init; } = string.Empty;
    public long Length { get; init; }
    public Stream Stream { get; init; } = null!;
}