using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Application.Interfaces.Context;

public interface IQuillsDbContext
{
    public Task<Campaign?> GetCampaignByIdAsync(CampaignId id);
    
    public Task<Campaign?> GetCampaignByIdWithInvitesAsync(CampaignId id);

    public Task<IQueryable<Campaign>> GetCampaigns(IReadOnlyList<Guid> campaignIds, CancellationToken cancellation);

    Task<Campaign> CreateNewCampaign(Campaign campaign, CancellationToken cancellationToken);
    
    public Task Save(CancellationToken cancellationToken);
}