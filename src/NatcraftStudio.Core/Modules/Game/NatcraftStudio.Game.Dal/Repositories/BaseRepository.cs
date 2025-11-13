using NatcraftStudio.Game.Application.__Common.Contexts;

namespace NatcraftStudio.Game.Dal.Repositories;

public abstract class BaseRepository
{
    protected readonly IGameDbContext _context;

    protected BaseRepository(IGameDbContext context)
    {
        _context = context;
    }
}