using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Assets.Application.Features.Definitions;

public record CreateAssetDefinitionsCommand : IBaseCommand<IReadOnlyList<Guid>>
{
    public required Guid CampaignId { get; init; }
}