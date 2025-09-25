using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Domain.CacheModels.Campaigns;
using NatcraftStudio.Quills.Domain.Common.Validation.RuleConstants;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignProfile;

public record CacheCampaignProfileCommand : BaseProgressRequest, IBaseCommand<CampaignCacheResponse>
{
    [Required]
    [MinLength(ValidationRulesConstants.CampaignTitleMinimumLength)]
    [MaxLength(ValidationRulesConstants.CampaignSynopsysMaximumLength)]
    public required string Title { get; init; }

    [MinLength(ValidationRulesConstants.CampaignSynopsysMinimumLength)]
    [MaxLength(ValidationRulesConstants.CampaignSynopsysMaximumLength)]
    public string? Synopsys { get; init; }

    [Required] 
    public required IReadOnlyCollection<string> Tags { get; init; } = new List<string>();
}