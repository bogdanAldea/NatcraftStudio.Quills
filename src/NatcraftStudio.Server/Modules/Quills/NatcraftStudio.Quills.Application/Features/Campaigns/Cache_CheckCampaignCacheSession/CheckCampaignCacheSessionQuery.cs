using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Services.ProgressCache;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_CheckCampaignCacheSession;

public record CheckCampaignCacheSessionQuery : IBaseQuery<CampaignCacheResponse?> {}