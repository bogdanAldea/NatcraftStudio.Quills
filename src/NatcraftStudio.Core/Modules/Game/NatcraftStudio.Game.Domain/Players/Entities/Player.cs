using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Game.Domain.__Common.Identifiers;

namespace NatcraftStudio.Game.Domain.Players.Entities;

public class Player : AggregateRoot, IEntity<PlayerId>
{
    public PlayerId Id { get; init; }

    private readonly List<Character> _characters = new();

    public CampaignId CampaignId { get; init; }

    public MemberId MemberId { get; init; }

    public UserIdentityId UserIdentityId { get; init; }

    public IReadOnlyCollection<Character> Characters => _characters;

    public static Player CreateAsync(CampaignId campaignId, MemberId memberId, UserIdentityId userIdentityId)
    {
        var player = new Player
        {
            Id = new PlayerId(Guid.NewGuid()),
            CampaignId = campaignId,
            MemberId = memberId,
            UserIdentityId = userIdentityId,
        };
        return player;
    }

    public void AddCharacter(Character newCharacter)
    {
        if (_characters.Any(character => character.IsActive))
            throw new DomainValidationException("There is already an active player. You cannot add any characters yet.");
        
        _characters.Add(newCharacter);
    }
}