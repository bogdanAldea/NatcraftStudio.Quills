using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Game.Contracts.Campaigns.Requests;

public record CampaignPictureRequest : BaseProgressRequest
{
    public required IApplicationFile File { get; init; }
    public string? Url { get; init; }
}