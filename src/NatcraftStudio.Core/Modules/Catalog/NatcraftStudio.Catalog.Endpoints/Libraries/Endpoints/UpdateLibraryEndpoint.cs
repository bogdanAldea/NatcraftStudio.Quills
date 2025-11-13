using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class UpdateLibraryEndpoint
    : BaseLibraryEndpointWithRequest<LibraryRequest, Guid>
{
    public UpdateLibraryEndpoint(ILibraryService service) : base(service)
    {
    }

    protected override void Method()
    {
        Patch("{libraryId}/update");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(LibraryRequest req, CancellationToken ct)
    {
        var libraryId = GetLibraryIdFromRoute();
        var result = await _service.UpdateLibrary(libraryId, req, ct);
        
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