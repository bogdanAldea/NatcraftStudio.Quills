namespace NatcraftStudio.SharedKernel.Core.Base;

public class BasePicture
{
    public string FileName { get; init; } = null!;
    
    public long Size { get; init; }
    
    public string Url { get; init; } = null!;
}