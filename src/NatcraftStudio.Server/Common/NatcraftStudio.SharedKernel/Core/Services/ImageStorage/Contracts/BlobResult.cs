namespace NatcraftStudio.SharedKernel.Core.Base;

public enum BlobResultType
{
    Success,
    Failure
}

public class BlobResult
{
    public string Path { get; set; }
    public string Url { get; set; }
    public string ContentType { get; set; }
    public long SizeBytes { get; set; }
}