using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http.Headers;
using NatcraftStudio.Quills.Application.Features.Campaigns;
using NatcraftStudio.Quills.Contracts.Campaigns.Requests;

namespace NatcraftStudio.Quills.Endpoints;

public abstract class BaseQuillsEndpointWithRequest<TRequest, TResponse> : Endpoint<TRequest, TResponse>
{
    private const string Tag = "Quills";
    private const string AuthScheme = "Bearer";
    protected readonly IMediator _mediator;

    protected BaseQuillsEndpointWithRequest(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    protected abstract string Route { get; }
    protected abstract void Method(string route);
    protected virtual string[] Tags { get; set; } = ["Quills"];
    protected virtual bool ShouldEnableFileUpload => false;
    protected virtual bool ShouldEnableFormData => false;
    

    protected virtual void EnableFileUpload()
    {
        if (ShouldEnableFileUpload)
            AllowFileUploads();
    }
    
    public override void Configure()
    {
        Method(Route);
        AuthSchemes(AuthScheme);
        Tags(Tags);
        EnableFileUpload();
    }
}