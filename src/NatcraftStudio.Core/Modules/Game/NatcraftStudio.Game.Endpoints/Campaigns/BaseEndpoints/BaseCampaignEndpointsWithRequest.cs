using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Services;

namespace NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

public abstract class BaseCampaignEndpointsWithRequest<TRequest, TResponse> 
    : BaseCampaignEndpoint<TRequest, TResponse> where TRequest : notnull
{
    protected BaseCampaignEndpointsWithRequest(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService) { }
}