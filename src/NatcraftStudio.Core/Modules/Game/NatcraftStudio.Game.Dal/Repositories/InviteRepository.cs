using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Invites.Entities;
using NatcraftStudio.Game.Domain.Invites.Repositories;

namespace NatcraftStudio.Game.Dal.Repositories;

public class InviteRepository : BaseRepository, IInviteRepository
{
    public InviteRepository(IGameDbContext context) : base(context)
    {
        Console.WriteLine($"Repo ctx: {context.GetHashCode()}");
    }

    public Invite CreateInvite(Invite invite)
    {
        var result = _context.Invites.Add(invite);
        return result.Entity;
    }

    public Invite UpdateInvite(Invite invite)
    {
        var result = _context.Invites.Update(invite);
        return result.Entity;
    }
}