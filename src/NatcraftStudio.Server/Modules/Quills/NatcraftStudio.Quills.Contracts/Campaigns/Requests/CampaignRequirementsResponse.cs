using NatcraftStudio.SharedKernel.Core.Enums;
using NatcraftStudio.SharedKernel.Core.Requirements;

namespace NatcraftStudio.Quills.Contracts.Campaigns.Requests;

public record CampaignRequirementsResponse
{
    public required StringPropertyRequirement TitleRequirement { get; init; }
    public required StringPropertyRequirement SynopsisRequirement { get; init; }
    public required StringPropertyRequirement ThemesRequirement { get; init; }
    public required StringPropertyRequirement PictureRequirement { get; init; }
    public required CollectionPropertyRequirement<PublicationSettingCode> PublicationRequirement { get; init; }
    
}