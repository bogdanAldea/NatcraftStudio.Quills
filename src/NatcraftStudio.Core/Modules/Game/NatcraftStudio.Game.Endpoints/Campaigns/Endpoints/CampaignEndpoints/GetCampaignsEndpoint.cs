using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class GetCampaignsEndpoint 
    : BaseCampaignEndpointsWithRequest<PagedCampaignRequest, PagedCampaignResponse> 
{
    public GetCampaignsEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }
    
    protected override void Method()
    {
        Get("");
    }

    public override async Task<Results<Ok<PagedCampaignResponse>, ProblemHttpResult>> ExecuteAsync(
        PagedCampaignRequest req, 
        CancellationToken ct)
    {
        var result = await _readService.GetCampaignsForUserAsync(req, ct);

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