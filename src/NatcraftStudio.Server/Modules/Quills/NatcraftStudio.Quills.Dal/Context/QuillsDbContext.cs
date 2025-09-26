using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NatcraftStudio.Quills.Application.Interfaces.Context;
using NatcraftStudio.Quills.Domain.Aggregates.Campaigns;
using NatcraftStudio.Quills.Domain.Common;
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
        throw new NotImplementedException();
    }

    public Task<IQueryable<Campaign>> GetCampaigns(IReadOnlyList<Guid> campaignIds, CancellationToken cancellation)
    {
        var convertedCampaignIds = campaignIds
            .Select(campaignId => new CampaignId(campaignId))
            .ToList();

        return Task.Run(() => Campaigns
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