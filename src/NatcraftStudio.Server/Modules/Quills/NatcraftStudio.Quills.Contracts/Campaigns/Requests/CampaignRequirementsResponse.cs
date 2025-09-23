using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Quills.Contracts.Campaigns.Requests;

public record CampaignRequirementsResponse
{
    public required StringPropertyRequirement TitleRequirement { get; init; } = new();
    public required StringPropertyRequirement SynopsisRequirement { get; init; } = new();
    public required StringPropertyRequirement ThemesRequirement { get; init; } = new();
    public required StringPropertyRequirement PictureRequirement { get; init; } = new();
    public required CollectionPropertyRequirement<PublicationSettingCode> PublicationRequirement { get; init; } = new();

}