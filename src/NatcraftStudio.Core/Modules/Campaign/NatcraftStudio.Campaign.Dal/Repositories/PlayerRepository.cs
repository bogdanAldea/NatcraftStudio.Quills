using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Campaign.Domain.Players.Repositories;

namespace NatcraftStudio.Campaign.Dal.Repositories;
public class PlayerRepository : IPlayerRepository
{
    public Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
