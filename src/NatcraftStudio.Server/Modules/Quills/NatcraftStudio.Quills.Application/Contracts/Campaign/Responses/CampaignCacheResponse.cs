using NatcraftStudio.SharedKernel.Core.Base;

namespace NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;

public record CampaignCacheResponse
{
    public string SessionId { get; set; } = string.Empty;
    
    public string Title { get; set; } = string.Empty;
    
    public string? Synopsys { get; set; }
    
    public string? Picture { get; set; }

    public IReadOnlyCollection<string> Tags { get; set; } = new List<string>();
    
    public IntVerbose? Mode { get; set; }
    
    public IntVerbose? Publication { get; set; }
    
    public List<IntVerbose> CompletedSteps { get; init; } = new List<IntVerbose>();
    
    public List<IntVerbose> RequiredSteps { get; init; } = new List<IntVerbose>();
}