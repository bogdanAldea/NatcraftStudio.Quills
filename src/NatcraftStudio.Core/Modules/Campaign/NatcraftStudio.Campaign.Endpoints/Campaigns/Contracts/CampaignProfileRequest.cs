using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Campaign.Domain.Campaigns.Validators.Validation.RuleConstants;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Contracts;

public record CampaignProfileRequest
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