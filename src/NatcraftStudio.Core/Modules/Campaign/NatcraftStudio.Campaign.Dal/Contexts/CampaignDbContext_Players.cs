using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Campaign.Domain.Players.Entities;

namespace NatcraftStudio.Campaign.Dal.Contexts;

public partial class CampaignDbContext
{
    public Task<Player?> GetPlayerByUserIdentity(string userIdentity, CancellationToken cancellationToken)
    {
        return Players.SingleOrDefaultAsync(player => player.UserIdentity == userIdentity, cancellationToken);
    }

    public async Task<Player> CreatePlayerAsync(Player player, CancellationToken cancellationToken)
    {
        var result = await Players.AddAsync(player, cancellationToken);
        await SaveAsync(cancellationToken);
        
        return result.Entity;
    }
}