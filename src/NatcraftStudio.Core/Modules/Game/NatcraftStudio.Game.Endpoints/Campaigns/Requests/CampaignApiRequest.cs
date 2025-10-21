using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Requests;

public record CampaignApiRequest
{
    public IFormFile? PictureFile { get; init; }
    public string PictureUrl { get; init; } = string.Empty;
    
    public required string Title { get; init; }
    public required string Synopsis { get; init; }
    public required IntVerbose Mode { get; set; }
    public required IntVerbose Publication { get; init; }
    public required IntVerbose GmMemberType { get; init; }
    public required IReadOnlyCollection<string> Tags { get; init; }
}