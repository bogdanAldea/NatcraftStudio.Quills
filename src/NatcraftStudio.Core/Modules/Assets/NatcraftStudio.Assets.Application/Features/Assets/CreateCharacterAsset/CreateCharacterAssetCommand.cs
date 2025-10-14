using NatcraftStudio.Assets.Domain;
using NatcraftStudio.Assets.Domain.Assets.Entities;
using NatcraftStudio.Assets.Domain.Common;
using NatcraftStudio.Core.SharedKernel.Core.CQRS;

namespace NatcraftStudio.Assets.Application.Features.CreateCharacterAsset;

public record CreateCharacterAssetCommand : IBaseCommand<Guid>
{
    public required LibraryId LibraryId { get; init; }
    public required AssetDefinitionId AssetDefinitionId { get; init; }
    public required IReadOnlyCollection<PropertyValue> PropertyValues { get; init; }
}