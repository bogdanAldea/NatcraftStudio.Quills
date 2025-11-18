using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Players.Entities;
using NatcraftStudio.Game.Domain.Players.Repositories;

namespace NatcraftStudio.Game.Dal.Repositories;

public class PlayerAggregateRepository : BaseRepository, IPlayerAggregateRepository
{
    public PlayerAggregateRepository(IGameDbContext context) : base(context)
    {
    }

    public Player CreatePlayer(Player player)
    {
        var result = _context.Players.Add(player);
        return result.Entity;
    }
}