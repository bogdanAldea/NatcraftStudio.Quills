using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Endpoints.Assets.Groups;
using NatcraftStudio.Catalog.Endpoints.Libraries.Groups;

namespace NatcraftStudio.Catalog.Endpoints.Assets.BaseEndpoints;

public abstract class BaseAssetEndpoint<TRequest, TResponse>
    : Endpoint<TRequest, Results<Ok<TResponse>, ProblemHttpResult>> where TRequest : notnull
{
    protected readonly IAssetWriteService _writeService;
    protected readonly IAssetReadService _readService;

    protected BaseAssetEndpoint(
        IAssetWriteService writeService, 
        IAssetReadService readService)
    {
        _writeService = writeService;
        _readService = readService;
    }
    
    public override void Configure()
    {
        Method();

        if (UploadFiles)
        {
            Group<IgnorableAssetGroup>();
            AllowFileUploads();
        }

        else
        {
            Group<AssetGroup>();
        }
    }
    
    protected abstract void Method();
    
    protected bool UploadFiles { get; set; } = false;

    protected Guid GetIdFromRoute(string param)
    {
        try
        {
            return Route<Guid>(param);
        }
        catch (Exception)
        {
            return Guid.Empty;
        }
    }
}