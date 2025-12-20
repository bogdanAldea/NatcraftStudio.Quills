using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.WriteService;
using NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;
using NatcraftStudio.Catalog.Endpoints.Libraries.Groups;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly ILibraryWriteService _writeService;
    protected readonly ILibraryReadService _readService;

    protected BaseLibraryEndpoint(
        ILibraryWriteService writeService, 
        ILibraryReadService readService)
    {
        _writeService = writeService;
        _readService = readService;
    }
    
    public override void Configure()
    {
        Method();
        Group<LibraryGroup>();
    }
    
    protected abstract void Method();

    protected Guid GetLibraryIdFromRoute()
    {
        try
        {
            return Route<Guid>("libraryId");
        }
        catch (Exception e)
        {
            return Guid.Empty;
        }
    }
}