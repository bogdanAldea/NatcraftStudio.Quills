using MediatR;
using NatcraftStudio.Quills.Application.Features.Campaigns;
using NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;
using NatcraftStudio.Quills.Contracts.Campaigns.Requests;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Endpoints;

public class GetCampaignRequirements : BaseQuillsEndpointWithRequest<GetCampaignRequirementsQuery, CampaignRequirementsResponse>
{
    public GetCampaignRequirements(IMediator mediator) : base(mediator) { }
    
    protected override string Route => "requirements";
    
    protected override void Method(string route) => Get(route);
    

    public override async Task HandleAsync(GetCampaignRequirementsQuery req, CancellationToken ct)
    {
       
        var result = await _mediator.Send(req, ct);
        
        if (result.IsSuccess)
            await Send.OkAsync(result.Payload.Value, ct);

        else
            await Send.NotFoundAsync(ct);
    }
}