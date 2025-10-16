using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Dal.Contexts;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Repositories;

namespace NatcraftStudio.Catalog.Dal.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly ICatalogDbContext _context;

    public LibraryRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public Library CreateLibrary(Library library)
    {
        var result = _context.Libraries.Add(library);
        return result.Entity;
    }
}