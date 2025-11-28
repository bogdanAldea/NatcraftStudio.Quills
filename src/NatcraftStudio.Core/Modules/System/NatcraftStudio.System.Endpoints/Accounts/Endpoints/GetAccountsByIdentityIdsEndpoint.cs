using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Endpoints.Accounts.BaseEndpoints;

namespace NatcraftStudio.System.Endpoints.Accounts.Endpoints;

public class GetAccountsByIdentityIdsEndpoint
    : BaseAccountEndpointsWithRequest<AccountsRequest, IReadOnlyCollection<AccountResponse>>
{
    public GetAccountsByIdentityIdsEndpoint(IAccountService service) : base(service)
    {
    }

    protected override void Method()
    {
        Get("identities");
    }

    public override async Task<Results<Ok<IReadOnlyCollection<AccountResponse>>, ProblemHttpResult>> ExecuteAsync(
        AccountsRequest req, 
        CancellationToken ct)
    {
        var result = await _service.GetAccountsByIdentityIdsAsync(req, ct);
        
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