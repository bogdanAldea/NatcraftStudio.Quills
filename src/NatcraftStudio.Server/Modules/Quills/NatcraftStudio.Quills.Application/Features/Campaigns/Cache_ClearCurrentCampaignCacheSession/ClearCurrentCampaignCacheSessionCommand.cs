using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Cache_ClearCurrentCampaignCacheSession;

public record ClearCurrentCampaignCacheSessionCommand : IBaseCommand<string>;