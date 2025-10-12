using NatcraftStudio.Campaign.Domain.Campaigns.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NatcraftStudio.Campaign.Dal.Repositories;
public class CampaignRepository : ICampaignRepository
{
    public Task<Domain.Campaigns.Entities.Campaign> CreateCampaignAsync(Domain.Campaigns.Entities.Campaign campaign, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
