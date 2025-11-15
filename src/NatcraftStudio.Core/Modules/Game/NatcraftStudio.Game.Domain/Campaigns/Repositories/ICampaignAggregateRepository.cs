namespace NatcraftStudio.Game.Domain.Campaigns.Repositories;
public interface ICampaignAggregateRepository
{
    Entities.Campaign CreateCampaign(Entities.Campaign campaign);
    Entities.Campaign UpdateCampaign(Entities.Campaign campaign);
}
