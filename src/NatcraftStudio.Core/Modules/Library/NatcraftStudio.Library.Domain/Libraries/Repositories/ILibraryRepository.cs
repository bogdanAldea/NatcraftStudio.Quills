namespace NatcraftStudio.Library.Domain.LibraryAggregate.Repositories;

public interface ILibraryRepository
{
    Entities.Library CreateLibrary(Entities.Library library);
}