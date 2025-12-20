using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;

public record LibraryRequirementOption : RequirementOption<LibraryOption>;

public record LibraryOption
{
    public required Guid LibraryId { get; init; }
    public required string Name { get; init; }
}