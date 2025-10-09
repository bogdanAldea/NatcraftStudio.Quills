using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Campaign.Application.Contracts.Campaigns;

public record CampaignCacheResponse
{
    public required string SessionId { get; init; }
    public string? Title { get; set; } = string.Empty;
    
    public string? Synopsys { get; set; } = string.Empty;
    
    public string? Picture { get; set; } = string.Empty;

    public IReadOnlyCollection<string> Tags { get; set; } = new List<string>();
    
    public IntVerbose? Mode { get; set; }
    
    public IntVerbose? Publication { get; set; }
    
    public List<IntVerbose> CompletedSteps { get; init; } = new List<IntVerbose>();
    
    public List<IntVerbose> RequiredSteps { get; init; } = new List<IntVerbose>();
}