using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;
using NatcraftStudio.Game.Contracts.Campaigns.Services;
using NatcraftStudio.Game.Endpoints.Campaigns.Groups;

namespace NatcraftStudio.Game.Endpoints.Campaigns.BaseEndpoints;

public abstract class BaseCampaignEndpointWithoutRequest<TResponse>
    : BaseCampaignEndpoint<EmptyRequest, TResponse>
{
    protected BaseCampaignEndpointWithoutRequest(
        ICampaignWriteService writeService, 
        ICampaignReadService readService, 
        IUserSessionService userSessionService) 
        : base(writeService, readService, userSessionService)  { }
}