using FastEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Groups;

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