using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;

public record AssetDefinitionRequirementOption : RequirementOption<AssetDefinitionOption>;

public record AssetDefinitionOption
{
    public required Guid DefinitionId { get; init; }
    public required string Name { get; init; }
    public required int AssetCode { get; set; }
}