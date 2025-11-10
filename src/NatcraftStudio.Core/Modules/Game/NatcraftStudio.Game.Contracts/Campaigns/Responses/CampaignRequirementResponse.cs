using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record CampaignRequirementResponse
{
    public StringPropertyRequirement TitleRequirement { get; init; } = null!;
    public StringPropertyRequirement SynopsisRequirement { get; init; } = null!;
    public StringPropertyRequirement PictureRequirement { get; set; } = null!;
    public CollectionPropertyRequirement<IntVerbose> ModeRequirement { get; set; } = null!;
    public CollectionPropertyRequirement<IntVerbose> PublicationRequirement { get; set; } = null!;
}