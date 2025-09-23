using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Identifiers;
using NatcraftStudio.SharedKernel.DataAccess.AbstractContexts;

namespace NatcraftStudio.Quills.Dal.Context;

public class QuillsDbContext : AbstractDbContext, IQuillsDbContext
{
    public QuillsDbContext(DbContextOptions<QuillsDbContext> options) 
        : base(options) { }
    
    protected override string Schema => "NatcraftStudio.Quills";

    private DbSet<Campaign> Campaigns { get; set; }
    
    public Task<Campaign?> GetCampaignByIdAsync(CampaignId id)
    {
        return Campaigns.SingleOrDefaultAsync(campaign => campaign.Id == id);
    }

    public Task<Campaign?> GetCampaignByIdWithInvitesAsync(CampaignId id)
    {
        return Campaigns
            .Include(campaign => campaign.Invites)
            .SingleOrDefaultAsync(campaign => campaign.Id == id);
    }

    public Task<IQueryable<Campaign>> GetCampaigns(IReadOnlyList<Guid> campaignIds, CancellationToken cancellation)
    {
        var convertedCampaignIds = campaignIds
            .Select(campaignId => new CampaignId(campaignId))
            .ToList();

        return Task.Run(() => Campaigns
            .Include(campaign => campaign.Profile)
            .Where(campaign => convertedCampaignIds.Contains(campaign.Id)), cancellation);
    }

    public async Task<Campaign> CreateNewCampaign(Campaign campaign, CancellationToken cancellationToken)
    {
        EntityEntry<Campaign> createdCampaign = await Campaigns.AddAsync(campaign, cancellationToken);

        await Save(cancellationToken);
        
        return createdCampaign.Entity;
    }


    public async Task Save(CancellationToken cancellationToken)
    {
        await SaveAsync(cancellationToken);
    }
}