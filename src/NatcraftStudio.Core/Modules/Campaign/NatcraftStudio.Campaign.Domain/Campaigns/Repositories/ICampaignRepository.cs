namespace NatcraftStudio.Campaign.Domain.Campaigns.Repositories;
public interface ICampaignRepository
{
    Entities.Campaign CreateCampaign(Entities.Campaign campaign);
    Entities.Campaign UpdateCampaign(Entities.Campaign campaign);
}
