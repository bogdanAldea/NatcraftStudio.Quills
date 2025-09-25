using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignSettings;

public record CacheCampaignSettingsCommand : BaseProgressRequest, IBaseCommand<CampaignCacheResponse>
{
    [Required]
    public required IntVerbose Mode { get; set; }
    
    [Required]
    public required IntVerbose Publication { get; set; }
}