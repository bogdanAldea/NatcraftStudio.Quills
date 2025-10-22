using NatcraftStudio.Catalog.Domain.Templates.Entities;

namespace NatcraftStudio.Catalog.Domain.Templates.Repositories;

public interface IAssetTemplateRepository
{
    int CreateAssetTemplates(IReadOnlyCollection<AssetTemplate> assetTemplates);
}