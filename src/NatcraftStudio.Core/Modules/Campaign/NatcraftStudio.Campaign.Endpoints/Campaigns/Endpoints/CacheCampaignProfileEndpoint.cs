using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignProfile;
using NatcraftStudio.Campaign.Endpoints.Campaigns.Contracts;
using NatcraftStudio.Campaign.Endpoints.Campaigns.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Endpoints;

public class CacheCampaignProfileEndpoint
    : Endpoint<CampaignProfileRequest, Results<Ok<CampaignCacheResponse>, BadRequest<Error>, NotFound<Error>>>
{
    private readonly IMediator _mediator;

    public CacheCampaignProfileEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public override void Configure()
    {
        Patch("cache-profile");
        Group<CampaignGroup>();
    }

    public override async Task<Results<Ok<CampaignCacheResponse>, BadRequest<Error>, NotFound<Error>>> 
        ExecuteAsync(CampaignProfileRequest req, CancellationToken ct)
    {
        var command = new CacheCampaignProfileCommand
        {
            Title = req.Title,
            Synopsys = req.Synopsys,
            Tags = req.Tags,
        };
        
        var result = await _mediator.Send(command, ct);
        
        if (result.IsSuccess)
        {
            return TypedResults.Ok(result.Payload.Value);
        }

        if (result.Error.Code == ErrorCode.NotFoundError)
        {
            return TypedResults.NotFound(result.Error);
        }
        
        return TypedResults.BadRequest(result.Error);
    }
}