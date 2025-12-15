using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

public class CreateLibraryEndpoint
    : BaseLibraryEndpointWithRequest<LibraryRequest, Guid>
{
    public CreateLibraryEndpoint(
        ILibraryWriteService writeService,
        ILibraryReadService readService) 
        : base(writeService, readService)
    {
    }

    protected override void Method()
    {
        Post("create");
    }

    public override async Task<Results<Ok<Guid>, ProblemHttpResult>> ExecuteAsync(LibraryRequest req, CancellationToken ct)
    {
        var result = await _writeService.CreateLibrary(req, ct);
        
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