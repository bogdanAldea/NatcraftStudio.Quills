namespace NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

public class IntVerbose : IVerbose<int>
{
    public string Name { get; init; } = null!;
    public int Value { get; init; }
}