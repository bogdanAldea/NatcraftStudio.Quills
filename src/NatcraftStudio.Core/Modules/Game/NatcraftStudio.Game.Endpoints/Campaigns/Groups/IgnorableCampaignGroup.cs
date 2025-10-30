using FastEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Groups;

public sealed class IgnorableCampaignGroup : Group
{
    public IgnorableCampaignGroup()
    {
        Configure("/campaigns/", definition =>
        {
            definition.AuthSchemes("Bearer");
            definition.Tags("Campaigns", "Ignore");
        });
    }
}