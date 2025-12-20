using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Libraries.Converters.Composite;

public class LibraryAggregateConverter : ILibraryAggregateConverter
{
    private readonly ILibraryConverter _libraryConverter;

    public LibraryAggregateConverter(ILibraryConverter libraryConverter)
    {
        _libraryConverter = libraryConverter;
    }

    public LibraryResponse From(Library library)
        => _libraryConverter.From(library);

    public IntVerbose From(EnumVerbose<LibraryPublicationCode> verbose)
        => _libraryConverter.From(verbose);

    public IntVerbose From(EnumVerbose<LibraryActivityCode> verbose)
        => _libraryConverter.From(verbose);
}