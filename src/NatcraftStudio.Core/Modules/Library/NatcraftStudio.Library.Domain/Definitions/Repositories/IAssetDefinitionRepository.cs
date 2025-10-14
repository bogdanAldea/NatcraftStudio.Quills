using NatcraftStudio.Library.Domain.Definitions.Entities;

namespace NatcraftStudio.Assets.Domain.Definitions.Repositories;

public interface IAssetDefinitionRepository
{
    IReadOnlyList<AssetDefinition> CreateAssetDefinitions(IReadOnlyList<AssetDefinition> assetDefinitions);
}