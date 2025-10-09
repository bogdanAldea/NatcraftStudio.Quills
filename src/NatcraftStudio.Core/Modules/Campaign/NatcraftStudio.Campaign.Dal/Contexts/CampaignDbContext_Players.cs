using NatcraftStudio.Campaign.Domain.Players.Entities;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public partial class CampaignDbContext
{
    public async Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken)
    {
        var result = await Players.AddAsync(player, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }
}