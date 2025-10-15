using NatcraftStudio.Library.Domain.Definitions.Entities;

namespace NatcraftStudio.Library.Domain.Definitions.Repositories;

public interface IAssetDefinitionRepository
{
    IReadOnlyList<AssetDefinition> CreateAssetDefinitions(IReadOnlyList<AssetDefinition> assetDefinitions);
}