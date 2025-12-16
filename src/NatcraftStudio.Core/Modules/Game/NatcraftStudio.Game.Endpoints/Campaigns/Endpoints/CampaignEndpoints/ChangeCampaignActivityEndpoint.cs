using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.BaseEntities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.CampaignEndpoints;

public class ChangeCampaignActivityEndpoint 
    : BaseCampaignEndpointsWithRequest<IntVerbose, Guid>
{
    public ChangeCampaignActivityEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService) { }

    protected override void Method()
    {
        Patch("{campaignId}/activity");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(IntVerbose req, CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();

        var request = new CampaignActivityRequest
        {
            BaseRequest = MapFromSession(),
            Activity = req
        };

        var result = await _writeService.ChangeCampaignActivityAsync(campaignId, request, ct);
        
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