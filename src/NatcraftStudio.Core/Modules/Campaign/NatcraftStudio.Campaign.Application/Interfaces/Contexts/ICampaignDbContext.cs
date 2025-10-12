using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Players.Entities;

namespace NatcraftStudio.Campaign.Application.Interfaces.Contexts;

public interface ICampaignDbContext
{ 
    public DbSet<Domain.Campaigns.Entities.Campaign> Campaigns { get; init; }

    public DbSet<Invite> Invites { get; init; }

    public DbSet<Player> Players { get; init; }
}