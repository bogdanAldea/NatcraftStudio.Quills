using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class ChangeLibraryActivityEndpoint
    : BaseLibraryEndpointWithRequest<LibraryActivityRequest, Guid>
{
    public ChangeLibraryActivityEndpoint(ILibraryService service) : base(service)
    {
    }

    protected override void Method()
    {
        Patch("{libraryId}/activity");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(
        LibraryActivityRequest req, 
        CancellationToken ct)
    {
        var libraryId = GetLibraryIdFromRoute();

        var result = await _service.ChangeActivityCode(libraryId, req, ct);
        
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