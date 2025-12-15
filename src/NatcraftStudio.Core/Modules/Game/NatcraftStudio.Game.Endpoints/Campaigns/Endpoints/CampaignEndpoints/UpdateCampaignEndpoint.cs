using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;
using NatcraftStudio.Game.Endpoints.Campaigns.Requests;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class UpdateCampaignEndpoint
    : BaseCampaignEndpointsWithRequest<CampaignApiRequest, Guid>
{
    public UpdateCampaignEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService) 
        : base(writeService, readService)
    {
        UploadFiles = true;
    }

    protected override void Method()
    {
        Patch("{campaignId}/update");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(CampaignApiRequest req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();
        
        var request = new CampaignRequest
        {
            Title = req.Title,
            Synopsis = req.Synopsis,
            Tags = req.Tags,
            Mode = req.Mode,
            Publication = req.Publication,
            PictureFile = req.PictureFile is not null
                ? new FormFileAdapter
                {
                    FileName = req.PictureFile.FileName,
                    ContentType = req.PictureFile.ContentType,
                    Length = req.PictureFile.Length,
                    Stream = req.PictureFile.OpenReadStream(),
                }
                : null,
        };
        
        var result = await _writeService.UpdateCampaignAsync(campaignId, request, ct);
        
        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}