using NatcraftStudio.Catalog.Domain.Definitions.Entities;

namespace NatcraftStudio.Catalog.Domain.Definitions.Repositories;

public interface IPropertyDefinitionRepository
{
    IReadOnlyCollection<PropertyDefinition> CreatePropertyDefinitions(IReadOnlyCollection<PropertyDefinition> propertyDefinitions);
}