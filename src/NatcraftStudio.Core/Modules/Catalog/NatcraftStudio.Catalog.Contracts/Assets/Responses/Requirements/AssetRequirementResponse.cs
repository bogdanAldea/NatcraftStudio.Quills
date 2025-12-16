using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;

public record AssetRequirementResponse
{
    public required StringPropertyRequirement NameRequirement { get; init; } = null!;
    public required ChipPropertyRequirement<string> TagsRequirement { get; init; } = null!;
    public required FilePropertyRequirement PictureRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<IntVerbose> PublicationRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<LibraryRequirementOption> LibraryRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<AssetDefinitionRequirementOption> AssetDefinitionRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<AssetTemplateRequirementOption> AssetTemplateRequirement { get; set; } = null!;
}