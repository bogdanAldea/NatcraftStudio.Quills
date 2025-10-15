using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.Libraries.Enums;

namespace NatcraftStudio.Library.Domain.Libraries.BuildModels;

public record LibraryBuildModel
{
    public required CampaignId CampaignId { get; init; }

    public required PrivacyCode PrivacyCode { get; init; }

    public required PublicationCode PublicationCode { get; init; }

    public required string Name { get; init; }
}