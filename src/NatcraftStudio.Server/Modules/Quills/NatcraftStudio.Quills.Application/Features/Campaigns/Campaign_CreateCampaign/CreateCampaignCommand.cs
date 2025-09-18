using NatcraftStudio.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Quills.Application.Features.Campaigns.Campaign_CreateCampaign;

public record CreateCampaignCommand : IBaseCommand<Guid>;