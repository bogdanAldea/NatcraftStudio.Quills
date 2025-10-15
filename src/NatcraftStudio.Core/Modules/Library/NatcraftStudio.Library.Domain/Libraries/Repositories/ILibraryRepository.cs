namespace NatcraftStudio.Library.Domain.Libraries.Repositories;

public interface ILibraryRepository
{
    Entities.Library CreateLibrary(Entities.Library library);
}