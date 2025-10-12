using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public partial class CampaignDbContext : AbstractDbContext, ICampaignDbContext
{
    public CampaignDbContext(DbContextOptions<CampaignDbContext> options) 
        : base(options) { }
    
    protected override string Schema => "CampaignModule";

    public DbSet<Domain.Campaigns.Entities.Campaign> Campaigns { get; init; }

    public DbSet<Invite> Invites { get; init; }

    public DbSet<Player> Players { get; init; }
}