using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;

namespace NatcraftStudio.Catalog.Domain.Libraries.Repositories;

public interface ILibraryRepository
{
    Library CreateLibrary(Library library);
    Library UpdateLibrary(Library library);
    bool DeleteLibrary(Library library);
}