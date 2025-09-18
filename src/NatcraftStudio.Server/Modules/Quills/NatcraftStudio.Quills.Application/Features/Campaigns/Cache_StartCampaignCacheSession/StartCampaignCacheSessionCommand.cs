using NatcraftStudio.Quills.Contracts.Campaigns.Responses;
using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_StartCampaignCacheSession;

public record StartCampaignCacheSessionCommand : IBaseCommand<CampaignCacheResponse>;