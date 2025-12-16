using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Requests;
using NatcraftStudio.Game.Contracts.Campaigns.Responses;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints.InviteEndpoints;

public class GetSendInvitesEndpoint
    : BaseCampaignEndpointsWithRequest<PagedCampaignRequest, PagedSentInviteResponse>
{
    public GetSendInvitesEndpoint(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }

    protected override void Method()
    {
        Get("{campaignId}/invites");
    }

    public override async Task<Results<Ok<PagedSentInviteResponse>, ProblemHttpResult>> ExecuteAsync(
        PagedCampaignRequest req, 
        CancellationToken ct)
    {
        var campaignId = GetCampaignIdFromRoute();
        
        var result = await _readService.GetSentInvitesAsync(campaignId, req, ct);
        
        if (result.IsSuccess)
            return TypedResults.Ok(result.Payload.Value);
        
        var problem = TypedResults.Problem(
            statusCode: StatusCodes.Status400BadRequest, 
            detail: result.Error.Message);

        return problem;
    }
}