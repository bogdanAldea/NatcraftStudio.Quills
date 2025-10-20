using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

public abstract class BaseCampaignEndpointsWithRequest<TRequest, TResponse> 
    : BaseCampaignEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseCampaignEndpointsWithRequest(ICampaignService service) 
        : base(service) { }
}