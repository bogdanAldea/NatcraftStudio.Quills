using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Libraries.Services;
using NatcraftStudio.Catalog.Endpoints.Libraries.Endpoints;

namespace NatcraftStudio.Catalog.Endpoints.Libraries.BaseEndpoints;

public abstract class BaseLibraryEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly ILibraryService _service;

    protected BaseLibraryEndpoint(ILibraryService service)
    {
        _service = service;
    }
    
    public override void Configure()
    {
        Method();
        Group<LibraryGroup>();
    }
    
    protected abstract void Method();
    
    protected Guid GetCampaignIdFromRoute() => Route<Guid>("campaignId");
    
    protected Guid GetLibraryIdFromRoute() => Route<Guid>("libraryId");
    
    protected Guid GetFolderIdFromRoute()   => Route<Guid>("folderId");
}