namespace NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

public interface IApplicationFile
{
    string FileName { get; }
    
    string ContentType { get; }
    
    long Length { get; }
    
    public Stream Stream { get; }
}