namespace NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

public interface IVerbose<TValue>
{
    public string Name { get; init; }
    public TValue Value { get; init; }
}