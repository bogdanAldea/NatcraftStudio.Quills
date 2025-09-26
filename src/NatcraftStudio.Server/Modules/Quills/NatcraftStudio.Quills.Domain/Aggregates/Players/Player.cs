using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Players;

public class Player : AggregateRoot<PlayerId>
{
    private readonly List<PlayingCharacter> _playingCharacters = new();
    
    public CampaignId CampaignId { get; set; }

    public IReadOnlyCollection<PlayingCharacter> PlayingCharacters => _playingCharacters;
}