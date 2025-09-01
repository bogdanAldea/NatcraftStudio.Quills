using FastEndpoints;
using MediatR;

namespace NatcraftStudio.Identity.Endpoints;

public abstract class BaseIdentityEndpointWithoutRequest<TResponse> : EndpointWithoutRequest<TResponse>
{
    private const string Tag = "Identity";
    private const string AuthScheme = "Bearer";
    protected readonly IMediator _mediator;

    protected BaseIdentityEndpointWithoutRequest(IMediator mediator)
    {
        _mediator = mediator;
    }

    public abstract string Route { get; }
    public abstract void Method(string route);
    
    public override void Configure()
    {
        Method(Route);
        AuthSchemes(AuthScheme);
        Tags(Tag);
    }
}