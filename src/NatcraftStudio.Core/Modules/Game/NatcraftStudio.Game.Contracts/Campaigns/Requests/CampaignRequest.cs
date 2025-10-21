using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CampaignRequest
{
    public IApplicationFile? PictureFile { get; init; }
    public string PictureUrl { get; init; } = string.Empty;
    
    public required string Title { get; init; }
    public required string Synopsis { get; init; }
    public required IntVerbose Mode { get; set; }
    public required IntVerbose Publication { get; init; }
    public required IntVerbose GmMemberType { get; init; }
    public required IReadOnlyCollection<string> Tags { get; init; }
}