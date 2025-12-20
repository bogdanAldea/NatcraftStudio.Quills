namespace NatcraftStudio.Core.SharedKernel.Core.Requirements;

public record RequirementOption<TData>
{
    public required Guid Id { get; init; }
    public required TData Data { get; set; }
}