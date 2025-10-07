using NatcraftStudio.Campaign.Domain.Identifiers;
using NatcraftStudio.Campaign.Domain.Invites.Entities;
using NatcraftStudio.Campaign.Domain.Players.Entities;

namespace NatcraftStudio.Campaign.Application.Interfaces.Contexts;

public interface ICampaignDbContext
{
    Task<Domain.Campaigns.Entities.Campaign?> GetCampaignByIdAsync(CampaignId id, CancellationToken cancellationToken);
    
    Task<Domain.Campaigns.Entities.Campaign> CreateCampaignAsync(Domain.Campaigns.Entities.Campaign campaign, CancellationToken cancellationToken);

    Task<Invite?> GetInviteByIdAsync(InviteId id, CancellationToken cancellationToken);
    
    Task<Invite> CreateInviteAsync(Invite invite, CancellationToken cancellationToken);
    
    Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken);
    
    Task Save(CancellationToken cancellationToken);
}