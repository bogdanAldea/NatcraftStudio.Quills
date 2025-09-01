using Microsoft.EntityFrameworkCore;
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

    public async Task Save(CancellationToken cancellationToken)
    {
        await SaveAsync(cancellationToken);
    }
}