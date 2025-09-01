using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignSettings;

public record CacheCampaignSettingsCommand : BaseProgressRequest, IBaseCommand<CampaignCacheResponse>
{
    [Required]
    public required IVerbose<int> Mode { get; set; }
    
    [Required]
    public required IVerbose<int> Publication { get; set; }
}