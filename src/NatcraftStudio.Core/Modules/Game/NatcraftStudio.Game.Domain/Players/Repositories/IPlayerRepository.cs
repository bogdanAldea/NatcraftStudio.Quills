using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Domain.Players.Repositories;
public interface IPlayerRepository
{
    Player CreatePlayer(Player player);
}
