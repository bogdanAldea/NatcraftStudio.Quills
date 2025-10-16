using NatcraftStudio.Catalog.Domain.Definitions.Entities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Repositories;

public interface IPropertyDefinitionRepository
{
    IReadOnlyList<PropertyDefinition> CreatePropertyDefinitions(IReadOnlyList<PropertyDefinition> propertyDefinitions);
}