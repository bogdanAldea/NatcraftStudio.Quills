using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Domain.Players.Repositories;
public interface IPlayerAggregateRepository
{
    Player CreatePlayer(Player player);
}
