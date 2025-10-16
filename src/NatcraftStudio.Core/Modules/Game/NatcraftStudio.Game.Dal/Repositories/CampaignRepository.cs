using NatcraftStudio.Game.Application.__Common.Contexts;
using NatcraftStudio.Game.Domain.Campaigns.Repositories;

namespace NatcraftStudio.Game.Dal.Repositories;

public class CampaignRepository : BaseRepository, ICampaignRepository
{
    public CampaignRepository(IGameDbContext context) : base(context)
    { }

    public Domain.Campaigns.Entities.Campaign CreateCampaign(Domain.Campaigns.Entities.Campaign campaign)
    {
        throw new NotImplementedException();
    }

    public Domain.Campaigns.Entities.Campaign UpdateCampaign(Domain.Campaigns.Entities.Campaign campaign)
    {
        throw new NotImplementedException();
    }
}