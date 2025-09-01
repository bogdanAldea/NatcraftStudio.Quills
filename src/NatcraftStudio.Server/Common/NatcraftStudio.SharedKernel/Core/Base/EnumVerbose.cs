namespace NatcraftStudio.SharedKernel.Core.Base;

public interface IVerbose<TValue>
{
    public string Name { get; init; }
    public TValue Value { get; init; }
}

public record IntVerbose : IVerbose<int>
{
    public required string Name { get; init; }
    public required int Value { get; init; }
}

public record EnumVerbose<TEnum> : IVerbose<TEnum> where TEnum : Enum
{
    public required string Name { get; init; }
    public required TEnum Value { get; init; }
}

public record EnumVerboseRequired<TEnum> : EnumVerbose<TEnum> where TEnum : Enum
{
    public required bool IsRequired { get; init; }
}

