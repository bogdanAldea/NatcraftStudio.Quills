using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class DeleteLibraryEndpoint
    : BaseLibraryEndpointWithoutRequest<bool>

{
    public DeleteLibraryEndpoint(ILibraryService service) : base(service)
    {
    }

    protected override void Method()
    {
        Delete("{library}");
    }

    public override async Task<Results<Ok<bool>, ProblemHttpResult>> ExecuteAsync(EmptyRequest req, CancellationToken ct)
    {
        var libraryId = GetLibraryIdFromRoute();
        
        var result = await _service.DeleteLibrary(libraryId, ct);
        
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