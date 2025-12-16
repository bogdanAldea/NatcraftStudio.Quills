using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;

public record AssetTemplateRequirementOption : RequirementOption<AssetTemplateOption>;

public record AssetTemplateOption
{
    public required Guid TemplateId { get; init; }
    public required Guid DefinitionId { get; set; }
    public required string Name { get; set; }
}