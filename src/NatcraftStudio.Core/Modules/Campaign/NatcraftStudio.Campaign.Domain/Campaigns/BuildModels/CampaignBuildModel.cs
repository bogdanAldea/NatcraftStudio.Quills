using NatcraftStudio.Campaign.Domain.Campaigns.Enums;

namespace NatcraftStudio.Campaign.Domain.Campaigns.BuildModels;

public record CampaignBuildModel
{
    public required string Title { get; init; }

    public string? Synopsis { get; init; }

    public required string PictureUrl { get; init; }

    public required IReadOnlyCollection<string> Tags { get; set; }

    public required ModeCode Mode { get; init; }

    public required PublicationCode Publication { get; init; }
}