using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Domain.Identifiers;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public partial class CampaignDbContext
{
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
    
    public async Task<IQueryable<Domain.Campaigns.Entities.Campaign>> GetCampaignsAsync(CancellationToken cancellationToken)
    {
        return Campaigns.AsQueryable();
    }
}