using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Dtos;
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
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService) 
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
        
        var request = new CampaignAddEditRequest
        {
            BaseRequest = MapFromSession(),
            Campaign = MapFromRequest(req)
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
    
    private CampaignRequest MapFromRequest(CampaignApiRequest request)
    {
        return new CampaignRequest
        {
            Title = request.Title,
            Synopsis = request.Synopsis,
            Tags = request.Tags,
            Mode = request.Mode,
            Publication = request.Publication,
            PictureFile = request.PictureFile is not null
                ? new FormFileAdapter
                {
                    FileName = request.PictureFile.FileName,
                    ContentType = request.PictureFile.ContentType,
                    Length = request.PictureFile.Length,
                    Stream = request.PictureFile.OpenReadStream(),
                }
                : null,
        };
    }
}