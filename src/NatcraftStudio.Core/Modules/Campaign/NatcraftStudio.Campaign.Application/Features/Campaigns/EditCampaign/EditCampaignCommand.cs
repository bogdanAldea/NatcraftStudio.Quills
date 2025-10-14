using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.EditCampaign;

public record EditCampaignCommand : IBaseCommand<Guid>
{
    public required Guid CampaignId { get; init; }
}