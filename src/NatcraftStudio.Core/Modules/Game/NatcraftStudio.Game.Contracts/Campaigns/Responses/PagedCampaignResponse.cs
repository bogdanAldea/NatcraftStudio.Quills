using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Game.Contracts.Campaigns.Responses;

public record PagedCampaignResponse : PagedResult<CampaignResponse>;