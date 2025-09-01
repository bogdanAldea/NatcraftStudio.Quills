using NatcraftStudio.Quills.Contracts.Campaigns.Requests;
using NatcraftStudio.SharedKernel.Core.CQRS;
using NatcraftStudio.SharedKernel.Core.Identifiers;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_GetCampaignRequirements;

public class GetCampaignRequirementsQuery : IBaseQuery<CampaignRequirementsResponse>
{
    public required CampaignId? CampaignId { get; init; }
}