namespace NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

public class VerboseRequired<TValue> : IVerbose<TValue>
{
    public string Name { get; init; } = null!;
    public TValue Value { get; init; } = default!;
    public required bool IsRequired { get; init; }
}