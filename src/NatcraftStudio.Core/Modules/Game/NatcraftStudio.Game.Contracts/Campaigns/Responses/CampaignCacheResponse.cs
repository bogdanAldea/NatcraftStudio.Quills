using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record CampaignCacheResponse
{
    public required string SessionId { get; init; }
    
    public required int ValidatingStep { get; set; }
    
    public required int NextStep { get; set; }
    
    public required List<int> CompletedSteps { get; set; }
    
    public required List<IntVerbose> RequiredSteps { get; set; }
    
    public required bool IsComplete { get; set; }
    
    public string? Title { get; set; } = string.Empty;
    
    public string? Synopsys { get; set; } = string.Empty;
    
    public BlobResult? Picture { get; set; }
    
    public IVerbose<int>? Mode { get; set; }
    
    public IVerbose<int>? Publication { get; set; }
    
    public IVerbose<int>? MemberRole { get; set; }

    public IReadOnlyCollection<string> Tags { get; set; } = new List<string>();
}