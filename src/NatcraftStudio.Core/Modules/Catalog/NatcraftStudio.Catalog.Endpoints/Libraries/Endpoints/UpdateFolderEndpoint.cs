using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class UpdateFolderEndpoint
    : BaseLibraryEndpointWithRequest<FolderRequest, Guid>
{
    public UpdateFolderEndpoint(ILibraryService service) : base(service)
    {
    }

    protected override void Method()
    {
        Patch("{libraryId}/folders/{folderId}/update");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(FolderRequest req, CancellationToken ct)
    {
        var libraryId = GetLibraryIdFromRoute();
        var folderId = GetFolderIdFromRoute();
        
        var result = await _service.UpdateFolder(libraryId, folderId, req, ct);
        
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