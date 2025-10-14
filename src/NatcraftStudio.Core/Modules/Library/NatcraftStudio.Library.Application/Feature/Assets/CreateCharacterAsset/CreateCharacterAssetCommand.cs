using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Library.Domain.Assets.Entities;
using NatcraftStudio.Library.Domain.Common;

namespace NatcraftStudio.Library.Application.Feature.Assets.CreateCharacterAsset;

public record CreateCharacterAssetCommand : IBaseCommand<Guid>
{
    public required LibraryId LibraryId { get; init; }
    public required AssetDefinitionId AssetDefinitionId { get; init; }
    public required IReadOnlyCollection<PropertyValue> PropertyValues { get; init; }
}