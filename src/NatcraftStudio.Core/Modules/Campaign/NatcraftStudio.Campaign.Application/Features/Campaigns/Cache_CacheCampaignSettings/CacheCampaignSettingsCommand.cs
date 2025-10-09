using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignSettings;

public record CacheCampaignSettingsCommand : IBaseCommand<CampaignCacheResponse>
{
    public required IntVerbose Mode { get; set; }
    
    public required IntVerbose Publication { get; set; }
}