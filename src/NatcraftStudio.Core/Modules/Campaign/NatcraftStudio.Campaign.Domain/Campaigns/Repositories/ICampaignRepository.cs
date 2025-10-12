using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NatcraftStudio.Campaign.Domain.Campaigns.Repository;
public interface ICampaignRepository
{
    Task<Entities.Campaign> CreateCampaignAsync(Entities.Campaign campaign, CancellationToken cancellationToken);

}
