using NatcraftStudio.Library.Domain.Common;
using NatcraftStudio.Library.Domain.LibraryAggregate.Enums;

namespace NatcraftStudio.Library.Domain.LibraryAggregate.BuildModels;

public record LibraryBuildModel
{
    public required CampaignId CampaignId { get; init; }

    public required PrivacyCode PrivacyCode { get; init; }

    public required PublicationCode PublicationCode { get; init; }

    public required string Name { get; init; }
}