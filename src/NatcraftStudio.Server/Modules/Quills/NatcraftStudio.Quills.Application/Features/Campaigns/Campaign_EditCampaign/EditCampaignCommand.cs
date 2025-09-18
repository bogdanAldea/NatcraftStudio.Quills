using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_EditCampaign;

public record EditCampaignCommand : IBaseCommand<Guid>
{
    public required Guid CampaignId { get; init; }
}