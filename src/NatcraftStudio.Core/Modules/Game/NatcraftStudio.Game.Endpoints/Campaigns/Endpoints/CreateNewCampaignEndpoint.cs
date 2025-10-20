using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.Endpoints;

public class CreateNewCampaignEndpoint :  EndpointWithoutRequest<Results<Ok<Guid>, BadRequest<string>>>
{
    private readonly ICampaignService _service;

    public CreateNewCampaignEndpoint(ICampaignService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Post("new-campaign");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<Guid>, BadRequest<string>>> ExecuteAsync(CancellationToken ct)
    {
        var result = await _service.CreateNewCampaignAsync(ct);

        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        return TypedResults.BadRequest(result.Error.Message);
    }
}