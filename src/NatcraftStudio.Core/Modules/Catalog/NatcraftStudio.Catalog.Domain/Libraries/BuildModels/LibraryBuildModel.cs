using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;

namespace NatcraftStudio.Catalog.Domain.Libraries.BuildModels;

public record LibraryBuildModel
{
    public required CampaignId CampaignId { get; init; }

    public required PrivacyCode PrivacyCode { get; init; }

    public required PublicationCode PublicationCode { get; init; }
    

    public required string Name { get; init; }
}