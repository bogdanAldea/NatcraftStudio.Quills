namespace NatcraftStudio.Game.Contracts.Players.Responses;

public record CharacterResponse
{
    public required Guid CharacterId { get; init; }

    public required Guid PlayerId { get; init; }

    public required bool IsActive { get; init; }
}