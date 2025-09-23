using FastEndpoints;
using MediatR;
using NatcraftStudio.Quills.Contracts.Campaigns.Requests;

namespace NatcraftStudio.Quills.Endpoints;

public abstract class BaseQuillsEndpointWithoutRequest<TResponse> : EndpointWithoutRequest<TResponse>
{
    private const string Tag = "Quills";
    private const string AuthScheme = "Bearer";
    protected readonly IMediator _mediator;

    protected BaseQuillsEndpointWithoutRequest(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    protected abstract string Route { get; }
    protected abstract void Method(string route);
    
    public override void Configure()
    {
        Method(Route);
        AuthSchemes(AuthScheme);
        Tags(Tag);
    }
}