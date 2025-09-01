namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;

public class PreparedBlob
{
    public string Path { get; init; } = null!;       
    public string FileName { get; init; } = null!;  
    public string ContentType { get; init; } = null!;
    public Stream Content { get; init; } = null!;
}