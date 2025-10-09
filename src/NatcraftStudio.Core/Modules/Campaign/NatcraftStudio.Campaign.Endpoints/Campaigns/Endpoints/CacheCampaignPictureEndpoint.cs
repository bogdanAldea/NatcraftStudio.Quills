using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Campaign.Application.Contracts.Campaigns;
using NatcraftStudio.Campaign.Application.Features.Campaigns.Cache_CacheCampaignPicture;
using NatcraftStudio.Campaign.Endpoints.Campaigns.Contracts;
using NatcraftStudio.Campaign.Endpoints.Campaigns.Groups;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Campaign.Endpoints.Campaigns.Endpoints;

public class CacheCampaignPictureEndpoint 
    : Endpoint<CampaignPictureRequest, Results<Ok<CampaignCacheResponse>, BadRequest<Error>, NotFound<Error>>>
{
    private readonly IMediator _mediator;

    public CacheCampaignPictureEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public override void Configure()
    {
        Patch("cache-picture");
        Group<CampaignGroup>();
        AllowFileUploads();
    }

    public override async Task<Results<Ok<CampaignCacheResponse>, BadRequest<Error>, NotFound<Error>>> 
        ExecuteAsync(CampaignPictureRequest req, CancellationToken ct)
    {
        var command = new CacheCampaignPictureCommand
        {
            SessionId = req.SessionId,
            ActionCode = req.ActionCode,
            Url = req.Url,

            File = new FormFileAdapter
            {
                FileName = req.File.FileName,
                ContentType = req.File.ContentType,
                Length = req.File.Length,
                Stream = req.File.OpenReadStream()
            }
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