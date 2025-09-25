using MediatR;
using NatcraftStudio.Identity.Application.Contracts.Accounts;
using NatcraftStudio.Identity.Application.Features;

namespace NatcraftStudio.Identity.Endpoints;

public class VerifyLoggedInUserEndpoint : BaseIdentityEndpointWithoutRequest<AccountResponse>
{
    public VerifyLoggedInUserEndpoint(IMediator mediator) : base(mediator) { }
    public override string Route => "accounts/verify";
    public override void Method(string route) => Get(route);

    public override async Task HandleAsync(CancellationToken ct)
    {
        var command = new VerifyLoggedInUserCommand();
        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.NotFoundAsync(ct);
    }
}