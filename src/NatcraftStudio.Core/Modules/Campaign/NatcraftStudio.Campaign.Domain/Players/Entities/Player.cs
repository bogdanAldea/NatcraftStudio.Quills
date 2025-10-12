using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Players.Validators;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;

namespace NatcraftStudio.Campaign.Domain.Players.Entities;

public class Player : AggregateRoot, IEntity<PlayerId>
{
    public PlayerId Id { get; init; }

    private readonly List<Character> _characters = new();

    public CampaignId CampaignId { get; init; }

    public MemberId MemberId { get; init; }

    public string UserIdentity { get; init; } = null!;

    public IReadOnlyCollection<Character> Characters => _characters;

    public static async Task<Player> CreateAsync(CampaignId campaignId, MemberId memberId, CancellationToken cancellationToken)
    {
        var player = new Player
        {
            Id = new PlayerId(Guid.NewGuid()),
            CampaignId = campaignId,
            MemberId = memberId
        };
        
        await new PlayerValidator()
            .ValidateDomainModelAsync(player, cancellationToken);
        
        return player;
    }

    public async Task AddCharacter(Character character, CancellationToken cancellationToken)
    {
        _characters.Add(character);
    }
}