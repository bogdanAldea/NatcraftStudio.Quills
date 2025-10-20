using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.Caching.BaseProgressCache;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class CacheCampaignPictureEndpoint 
    : BaseCampaignEndpointsWithRequest<ApiFileRequest, CampaignCacheResponse>
{ 
    public CacheCampaignPictureEndpoint(ICampaignService service) : base(service)
    { }

    public override async Task<Results<Ok<CampaignCacheResponse>, ProblemHttpResult>> ExecuteAsync(ApiFileRequest req, CancellationToken ct)
    {
        var request = new CacheCampaignPictureRequest
        {
            SessionId = req.SessionId!,
            ActionCode = req.ActionCode,
            Url = req.Url!,
            File = new FormFileAdapter
            {
                FileName = req.File.FileName,
                ContentType = req.File.ContentType,
                Length = req.File.Length,
                Stream = req.File.OpenReadStream(),
            }
        };
        
        var result = await _service.CacheCampaignPictureAsync(request, ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }

    protected override void Method()
    {
        Patch("cache-picture");
    }

    protected override bool UploadFiles => true;
}

public record ApiFileRequest : BaseProgressRequest
{
    public IFormFile File { get; set; }
    public string Url { get; set; }
};