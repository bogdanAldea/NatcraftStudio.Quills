using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;

public record CampaignRequirementsResponse
{
    public required StringPropertyRequirement TitleRequirement { get; init; } = new();
    public required StringPropertyRequirement SynopsisRequirement { get; init; } = new();
    public required StringPropertyRequirement ThemesRequirement { get; init; } = new();
    public required StringPropertyRequirement PictureRequirement { get; init; } = new();
    public required CollectionPropertyRequirement<IntVerbose> ModeRequirement { get; init; } = new();
    public required CollectionPropertyRequirement<IntVerbose> PublicationRequirement { get; init; } = new();

}