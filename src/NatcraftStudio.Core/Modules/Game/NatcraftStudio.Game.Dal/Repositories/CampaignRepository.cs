using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Campaigns.Entities;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;

namespace NatcraftStudio.Game.Dal.Repositories;

public class CampaignRepository : BaseRepository, ICampaignRepository
{
    public CampaignRepository(IGameDbContext context) : base(context)
    { }

    public Campaign CreateCampaign(Campaign campaign)
    {
        var result = _context.Campaigns.Add(campaign);
        return result.Entity;
    }

    public Campaign UpdateCampaign(Campaign campaign)
    {
        var result = _context.Campaigns.Update(campaign);
        return result.Entity;
    }
}