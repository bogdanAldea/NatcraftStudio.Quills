using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Campaign.Domain.Players.Repositories;

namespace NatcraftStudio.Campaign.Dal.Repositories;
public class PlayerRepository : IPlayerRepository
{
    public Task<Player> CreatePlayer(Player player)
    {
        throw new NotImplementedException();
    }
}
