namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public class ChipPropertyRequirement<T>
    : AbstractPropertyRequirement<ChipPropertyRequirement<T>, List<T>>
{
    private readonly List<T> _values = new();
}