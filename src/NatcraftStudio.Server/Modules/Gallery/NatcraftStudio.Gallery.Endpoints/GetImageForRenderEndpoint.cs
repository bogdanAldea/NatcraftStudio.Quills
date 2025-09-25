using System.ComponentModel.DataAnnotations;
using FastEndpoints;
using MediatR;
using Microsoft.Extensions.Options;
using NatcraftStudio.SharedKernel.Core.Services.ImageStorage.Settings;

namespace NatcraftStudio.Gallery.Endpoints;

public record GetImageRequest
{
    [Required]
    public string ImageName { get; init; } = null!;
}

public class GetImageForRenderEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;
    private readonly IOptions<LocalStorageOptions> _options;

    public GetImageForRenderEndpoint(IMediator mediator, IOptions<LocalStorageOptions> options)
    {
        _mediator = mediator;
        _options = options;
    }

    public override void Configure()
    {
        Tags("Gallery");
        AuthSchemes("Bearer");
        Get("/images/{imageName}");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var imageName = Route<string>("imageName");
        var filePath = Path.Combine(_options.Value.RootPath, imageName);

        if (!System.IO.File.Exists(filePath))
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        var image = System.IO.File.OpenRead(filePath);
        await Send.StreamAsync(image, imageName, cancellation: ct);
    }
}