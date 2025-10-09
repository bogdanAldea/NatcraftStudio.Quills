using FastEndpoints;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Groups;

public sealed class CampaignGroup : Group
{
    public CampaignGroup()
    {
        Configure("/campaigns/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Campaigns");
        });
    }
}