using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Domain.Aggregates.Players;

public class PlayingCharacter : IEntity<PlayingCharacterId>
{
    public PlayingCharacterId Id { get; init; }
}