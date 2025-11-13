using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Players.Entities;

namespace NatcraftStudio.Game.Application.__Common.Contexts;

public interface IGameDbContext
{ 
    public DbSet<Campaign> Campaigns { get; set; }

    public DbSet<Player> Players { get; set; }
}