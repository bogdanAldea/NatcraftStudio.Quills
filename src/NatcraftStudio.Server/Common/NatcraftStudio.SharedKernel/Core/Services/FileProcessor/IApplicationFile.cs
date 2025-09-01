namespace NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Interfaces;

public interface IApplicationFile
{
    string FileName { get; }
    
    string ContentType { get; }
    
    long Length { get; }
    
    public Stream Stream { get; }
}