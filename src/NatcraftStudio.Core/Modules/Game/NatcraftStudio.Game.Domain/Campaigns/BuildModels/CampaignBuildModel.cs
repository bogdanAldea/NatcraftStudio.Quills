using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Game.Domain.Campaigns.Enums;

namespace NatcraftStudio.Game.Domain.Campaigns.BuildModels;

public sealed record CampaignBuildModel
{
    public required string CreatorId { get; init; }
    
    public required string Title { get; init; }

    public string? Synopsis { get; init; }

    public string PictureUrl { get; init; } = null!;

    public required ModeCode Mode { get; init; }

    public required PublicationCode Publication { get; init; }
    
    public required IReadOnlyCollection<string> Tags { get; init; }
}