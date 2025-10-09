using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Contracts;

public record CampaignPictureRequest : BaseProgressRequest
{
    [Required]
    public required IFormFile File { get; init; }

    public string? Url { get; set; }
}