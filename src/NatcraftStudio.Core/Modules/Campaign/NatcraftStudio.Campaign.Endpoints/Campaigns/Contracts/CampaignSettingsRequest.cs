using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Contracts;

public record CampaignSettingsRequest
{
    [Required]
    public required IntVerbose Mode { get; set; }
    
    [Required]
    public required IntVerbose Publication { get; set; }
}