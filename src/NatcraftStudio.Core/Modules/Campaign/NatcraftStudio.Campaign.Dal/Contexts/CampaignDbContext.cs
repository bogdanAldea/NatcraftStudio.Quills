using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Application.Interfaces.Contexts;
using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Players.Entities;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public class CampaignDbContext : AbstractDbContext, ICampaignDbContext
{
    protected override string Schema => "CampaignModule";

    public DbSet<Domain.Campaigns.Entities.Campaign> Campaigns { get; set; }

    public DbSet<Invite> Invites { get; set; }

    public DbSet<Player> Players { get; set; }

    public Task<Domain.Campaigns.Entities.Campaign?> GetCampaignByIdAsync(CampaignId id, CancellationToken cancellationToken)
    {
        return Campaigns
            .SingleOrDefaultAsync(invite => invite.Id == id, cancellationToken);
    }

    public async Task<Domain.Campaigns.Entities.Campaign> CreateCampaignAsync(Domain.Campaigns.Entities.Campaign campaign, CancellationToken cancellationToken)
    {
        var result =  await Campaigns.AddAsync(campaign, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }

    public Task<Invite?> GetInviteByIdAsync(InviteId id, CancellationToken cancellationToken)
    {
        return Invites
            .SingleOrDefaultAsync(invite => invite.Id == id, cancellationToken);
    }

    public async Task<Invite> CreateInviteAsync(Invite invite, CancellationToken cancellationToken)
    {
        var result =  await Invites.AddAsync(invite, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }

    public async Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken)
    {
        var result = await Players.AddAsync(player, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }

    public async Task Save(CancellationToken cancellationToken)
    {
        await SaveAsync(cancellationToken);
    }
}