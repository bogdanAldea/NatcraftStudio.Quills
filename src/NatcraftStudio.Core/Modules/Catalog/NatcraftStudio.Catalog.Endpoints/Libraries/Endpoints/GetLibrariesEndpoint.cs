using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class GetLibrariesEndpoint
    : BaseLibraryEndpoint<PagedLibraryRequest, PagedLibraryResponse> 
{
    public GetLibrariesEndpoint(
        ILibraryWriteService writeService,
        ILibraryReadService readService) 
        : base(writeService, readService)
    {
    }

    protected override void Method()
    {
        Get("");
    }

    public override async Task<Results<Ok<PagedLibraryResponse>, ProblemHttpResult>> ExecuteAsync(
        PagedLibraryRequest req, 
        CancellationToken ct)
    {
        
        var result = await _readService.GetLibrariesAsync(req, ct);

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