namespace NatcraftStudio.SharedKernel.Core.Base;

public record BaseTag
{
    public BaseTag() { }

    public BaseTag(string value)
    {
        Value = value;
    }
    
    public string Value { get; set; } = string.Empty;
}