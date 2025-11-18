using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.System.Contracts.Accounts.Services;
using NatcraftStudio.System.Endpoints.Accounts.Groups;

namespace NatcraftStudio.System.Endpoints.Accounts.BaseEndpoints;

public abstract class BaseAccountEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly IAccountService _service;

    protected BaseAccountEndpoint(IAccountService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Method();

        if (UploadFiles)
        {
            AllowFileUploads();
        }

        else
        {
            Group<AccountGroup>();
        }
    }

    protected abstract void Method();

    protected bool UploadFiles { get; set; } = false;
}