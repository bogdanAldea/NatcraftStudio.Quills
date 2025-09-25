namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;

public enum BlobResultType
{
    Success,
    Failure
}

public class BlobResult
{
    public string Path { get; init; } = null!;
    public string Url { get; init; } = null!;
    public string ContentType { get; init; } = null!;
    public long SizeBytes { get; init; }
    public string Location { get; init; } = null!;
}