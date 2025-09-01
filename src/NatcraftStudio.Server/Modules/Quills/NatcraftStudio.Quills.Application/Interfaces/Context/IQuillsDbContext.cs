using NatcraftStudio.Quills.Domain.Entities.Campaigns;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Application.Interfaces.Context;

public interface IQuillsDbContext
{
    public Task<Campaign?> GetCampaignByIdAsync(CampaignId id);
    
    public Task<Campaign?> GetCampaignByIdWithInvitesAsync(CampaignId id);

    public Task Save(CancellationToken cancellationToken);
}