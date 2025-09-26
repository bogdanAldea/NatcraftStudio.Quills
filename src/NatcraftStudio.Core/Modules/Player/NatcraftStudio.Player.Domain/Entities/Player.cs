using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Player.Domain.Common;

namespace NatcraftStudio.Player.Domain.Entities;

public class Player : AggregateRoot<PlayerId>
{
    private readonly List<Character> _characters = new();

    public CampaignId CampaignId { get; init; }

    public IReadOnlyCollection<Character> Characters => _characters;
}