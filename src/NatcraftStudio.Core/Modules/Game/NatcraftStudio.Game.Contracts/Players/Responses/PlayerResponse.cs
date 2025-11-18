namespace NatcraftStudio.Game.Contracts.Players.Responses;

public record PlayerResponse
{
    public required Guid PlayerId { get; init; }
    public required Guid CampaignId { get; init; }
    public required Guid MemberId { get; init; }
    public required string UserIdentityId { get; init; }
    public required IReadOnlyCollection<CharacterResponse> Characters { get; init; }
}

