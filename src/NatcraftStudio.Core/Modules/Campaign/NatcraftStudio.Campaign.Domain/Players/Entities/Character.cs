using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Campaign.Domain.Players.Entities;

public class Character : IEntity<CharacterId>
{
    public CharacterId Id { get; init; }

    public PlayerId PlayerId { get; init; }

    public bool IsActive { get; private set; }

    public static async Task<Character> CreateAsync(PlayerId playerId, CancellationToken cancellationToken)
    {
        var character = new Character
        {
            Id = new CharacterId(Guid.NewGuid()),
            PlayerId = playerId,
            IsActive = true
        };
        
        return await Task.Run(() => character, cancellationToken);
    }
}