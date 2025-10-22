using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Domain.Definitions.Entities;
using NatcraftStudio.Catalog.Domain.Definitions.Repositories;

namespace NatcraftStudio.Catalog.Dal.Repositories;

public class PropertyDefinitionRepository : IPropertyDefinitionRepository
{
    private readonly CatalogDbContext _context;

    public PropertyDefinitionRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public IReadOnlyCollection<PropertyDefinition> CreatePropertyDefinitions(IReadOnlyCollection<PropertyDefinition> propertyDefinitions)
    {
        _context.AddRange(propertyDefinitions);
        return propertyDefinitions;
    }
}