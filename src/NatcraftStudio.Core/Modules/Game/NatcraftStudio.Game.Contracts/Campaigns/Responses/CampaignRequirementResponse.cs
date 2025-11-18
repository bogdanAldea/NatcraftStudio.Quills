using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record CampaignRequirementResponse
{
    public required StringPropertyRequirement TitleRequirement { get; init; } = null!;
    public required StringPropertyRequirement SynopsisRequirement { get; init; } = null!;
    public required ChipPropertyRequirement<string> TagsRequirement { get; init; } = null!;
    public required FilePropertyRequirement PictureRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<IntVerbose> ModeRequirement { get; set; } = null!;
    public required CollectionPropertyRequirement<IntVerbose> PublicationRequirement { get; set; } = null!;
}