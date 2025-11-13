namespace NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

public record FormFileAdapter : IApplicationFile
{
    public required string FileName { get; init; }
    public string ContentType { get; init; } = string.Empty;
    public long Length { get; init; }
    public Stream Stream { get; init; } = null!;
}