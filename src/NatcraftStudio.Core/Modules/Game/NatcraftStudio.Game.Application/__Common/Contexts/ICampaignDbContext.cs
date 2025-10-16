using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Game.Domain.Invites.Entities;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.__Common.Contexts;

public interface IGameDbContext
{ 
    public DbSet<Domain.Campaigns.Entities.Campaign> Campaigns { get; init; }

    public DbSet<Invite> Invites { get; init; }

    public DbSet<Player> Players { get; init; }
}