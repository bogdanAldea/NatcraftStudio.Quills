using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CheckCampaignCacheSession;

public record CheckCampaignCacheSessionQuery 
    : BaseProgressRequest, IBaseQuery<CampaignCacheResponse?> {}