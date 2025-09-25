using System.ComponentModel.DataAnnotations;
using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignPicture;

public record CacheCampaignPictureCommand : BaseProgressRequest, IBaseCommand<CampaignCacheResponse>
{
    [Required]
    public required IApplicationFile File { get; init; }

    public string? Url { get; set; }
}