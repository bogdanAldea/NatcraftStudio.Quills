namespace NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

public class EnumVerbose<TEnum> : IVerbose<TEnum> where TEnum : Enum
{
    public string Name { get; init; } = null!;
    public TEnum Value { get; init; } = default!;
}