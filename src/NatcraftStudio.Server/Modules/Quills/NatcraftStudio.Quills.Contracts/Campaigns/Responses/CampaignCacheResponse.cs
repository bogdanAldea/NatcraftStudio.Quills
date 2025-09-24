using NatcraftStudio.SharedKernel.Core.Base;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Contracts;

namespace NatcraftStudio.Quills.Contracts.Campaigns.Responses;

public record CampaignCacheResponse
{
    public string SessionId { get; set; } = string.Empty;
    
    public string Title { get; set; } = string.Empty;
    
    public string? Synopsys { get; set; }
    
    public BlobResult? Picture { get; set; }

    public IReadOnlyCollection<string> Tags { get; set; } = new List<string>();
    
    public IntVerbose? Mode { get; set; }
    
    public IntVerbose? Publication { get; set; }
    
    public List<IntVerbose> CompletedSteps { get; init; } = new List<IntVerbose>();
    
    public List<IntVerbose> RequiredSteps { get; init; } = new List<IntVerbose>();
}