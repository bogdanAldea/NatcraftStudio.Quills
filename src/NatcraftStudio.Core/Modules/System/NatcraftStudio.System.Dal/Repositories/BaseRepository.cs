using NatcraftStudio.System.Application.__Common;

namespace NatcraftStudio.System.Dal.Repositories;

public abstract class BaseRepository
{
    protected readonly ISystemDbContext _context;

    protected BaseRepository(ISystemDbContext context)
    {
        _context = context;
    }
}