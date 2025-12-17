using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Asset;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Endpoints;

public class GetAssetsEndpoint
    : BaseAssetEndpointWithRequest<PagedAssetRequest, PagedAssetResponse>
{
    public GetAssetsEndpoint(
        IAssetWriteService writeService, 
        IAssetReadService readService) 
        : base(writeService, readService)
    {
    }

    protected override void Method()
    {
        Get("");
    }

    public override async Task<Results<Ok<PagedAssetResponse>, ProblemHttpResult>> ExecuteAsync(
        PagedAssetRequest req, 
        CancellationToken ct)
    {
        var result = await _readService.GetAssetsAsync(req, ct);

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