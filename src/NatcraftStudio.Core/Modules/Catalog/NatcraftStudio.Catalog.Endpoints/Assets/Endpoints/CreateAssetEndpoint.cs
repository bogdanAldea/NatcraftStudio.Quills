using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Assets.Requests;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;
using NatcraftStudio.Core.SharedKernel.Core.Services.FileProcessor;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Endpoints;

public class CreateAssetEndpoint
    : BaseAssetEndpointWithRequest<AssetApiRequest, Guid>
{
    public CreateAssetEndpoint(
        IAssetWriteService writeService, 
        IAssetReadService readService) 
        : base(writeService, readService)
    {
        UploadFiles = true;
    }

    protected override void Method()
    {
        Post("");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(AssetApiRequest req, CancellationToken ct)
    {
        var request = new AssetRequest
        {
            Name = req.Name,
            Tags = req.Tags,
            Publication = req.Publication,
            LibraryId = req.LibraryId,
            AssetDefinitionId = req.AssetDefinitionId,
            AssetTemplateId = req.AssetTemplateId,
            PictureFile = req.PictureFile is not null
                ? new FormFileAdapter
                {
                    FileName = req.PictureFile.FileName,
                    ContentType = req.PictureFile.ContentType,
                    Length = req.PictureFile.Length,
                    Stream = req.PictureFile.OpenReadStream()
                }
                : null,
        };
        
        var result = await _writeService.CreateAssetAsync(request, ct);
        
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