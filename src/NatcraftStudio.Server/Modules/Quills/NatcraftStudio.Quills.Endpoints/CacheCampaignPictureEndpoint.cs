using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CacheCampaignPicture;
using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.SharedKernel.Core.Services.FileProcessor;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Endpoints;

public class CacheCampaignPictureEndpoint
    : BaseQuillsEndpointWithRequest<ApiFileRequest, CampaignCacheResponse>
{
    public CacheCampaignPictureEndpoint(IMediator mediator) : base(mediator)
    {
    }

    protected override string Route => "cache-picture";
    
    protected override void Method(string route) => Post(route);
    protected override bool ShouldEnableFileUpload => true;
    protected override string[] Tags => new[] { "Quills", "Ignored" };

    public override async Task HandleAsync(
        ApiFileRequest request,
        CancellationToken ct)
    {
        var command = new CacheCampaignPictureCommand
        {
            SessionId = request.SessionId,
            Action = request.Action,
            Url = request.Url,
            File = new FormFileAdapter
            {
                FileName = request.File.FileName,
                ContentType = request.File.ContentType,
                Length = request.File.Length,
                Stream = request.File.OpenReadStream()
            }
        };

        var result = await _mediator.Send(command, ct);
        
        if (result is { IsSuccess: true, Payload.Value: not null })
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.ErrorsAsync(400, ct);
        
    }
}

public record ApiFileRequest : BaseProgressRequest
{
    public IFormFile File { get; set; }
    
    public string Url { get; set; }
};