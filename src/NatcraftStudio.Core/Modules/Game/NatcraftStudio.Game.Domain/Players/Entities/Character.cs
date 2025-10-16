using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Players.Entities;

public class Character : IEntity<CharacterId>
{
    public CharacterId Id { get; init; }

    public PlayerId PlayerId { get; init; }

    public bool IsActive { get; private set; }

    public static async Task<Character> CreateAsync(PlayerId playerId, string CharacterAssetId, CancellationToken cancellationToken)
    {
        var character = new Character
        {
            Id = new CharacterId(Guid.Parse(CharacterAssetId)),
            PlayerId = playerId,
            IsActive = true
        };
        
        return await Task.Run(() => character, cancellationToken);
    }
}