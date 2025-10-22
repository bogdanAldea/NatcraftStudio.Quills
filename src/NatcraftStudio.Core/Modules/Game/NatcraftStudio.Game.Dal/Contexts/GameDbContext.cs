using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Players.Entities;
using NatcraftStudio.Game.Domain.Stories.Entities;

namespace NatcraftStudio.Game.Dal.Contexts;

public class GameDbContext : CoreContext, IGameDbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) 
        : base(options) { }

    public GameDbContext(DbContextOptions<GameDbContext> options, IOutboxWriter outboxWriter)
        : base(options, outboxWriter)
    {
        Console.WriteLine($"GameDbContext ctx: {base.GetHashCode()}");
    }
    
    protected override string Schema => "GameDomain";

    public DbSet<Campaign> Campaigns { get; set; }

    public DbSet<Invite> Invites { get; set; }

    public DbSet<Player> Players { get; set; }

    public DbSet<Story> Stories { get; set; }
}