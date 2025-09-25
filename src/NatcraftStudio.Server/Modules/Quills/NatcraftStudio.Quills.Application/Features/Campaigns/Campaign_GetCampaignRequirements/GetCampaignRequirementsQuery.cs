using NatcraftStudio.Quills.Application.Contracts.Campaign.Responses;
using NatcraftStudio.Quills.Domain.Common;
using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;

public class GetCampaignRequirementsQuery : IBaseQuery<CampaignRequirementsResponse>
{
    public required CampaignId? CampaignId { get; init; }
}