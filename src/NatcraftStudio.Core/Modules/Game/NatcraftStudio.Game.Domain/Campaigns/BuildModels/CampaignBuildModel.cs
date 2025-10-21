using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Domain.Campaigns.BuildModels;

public sealed record CampaignBuildModel
{
    public required string Title { get; init; }

    public string? Synopsis { get; init; }

    public required string PictureUrl { get; init; }

    public required IReadOnlyCollection<string> Tags { get; set; }

    public required ModeCode Mode { get; init; }

    public required PublicationCode Publication { get; init; }
}