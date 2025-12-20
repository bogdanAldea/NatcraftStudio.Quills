using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Assets.Requests;
using NatcraftStudio.Catalog.Contracts.Assets.Responses;
using NatcraftStudio.Catalog.Contracts.Assets.Responses.Requirements;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Assets.Endpoints;

public class GetAssetRequirementEndpoint
    : BaseAssetEndpointWithRequest<AssetRequirementRequest, AssetRequirementResponse>
{
    public GetAssetRequirementEndpoint(
        IAssetWriteService writeService, 
        IAssetReadService readService) 
        : base(writeService, readService)
    {
    }

    protected override void Method()
    {
        Get("requirements");
    }

    public override async Task<Results<Ok<AssetRequirementResponse>, ProblemHttpResult>> ExecuteAsync(
        AssetRequirementRequest req, 
        CancellationToken ct)
    {
        var result = await _readService.GetAssetRequirementsAsync(req, ct);
        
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