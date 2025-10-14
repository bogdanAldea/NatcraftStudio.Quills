using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Campaign.Application.Features.Campaigns.CreateCampaign;

public record CreateCampaignCommand : IBaseCommand<Guid>;