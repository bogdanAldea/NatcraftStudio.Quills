using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.System.Contracts.Accounts.Requests;
using NatcraftStudio.System.Contracts.Accounts.Responses;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Endpoints.Accounts.BaseEndpoints;

namespace NatcraftStudio.System.Endpoints.Accounts.Endpoints;

public class CreateAccountEndpoint
    : BaseAccountEndpointsWithRequest<AccountRequest, AccountResponse>
{
    public CreateAccountEndpoint(IAccountService service) : base(service)
    {
    }

    protected override void Method()
    {
        Post("");
    }

    public override async Task<Results<Ok<AccountResponse>, ProblemHttpResult>> ExecuteAsync(
        AccountRequest req, 
        CancellationToken ct)
    {
        var result = await _service.CreateAccountAsync(req, ct);
        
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