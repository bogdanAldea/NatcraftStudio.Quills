using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Libraries.Converters;

public interface ILibraryConverter
{
    LibraryResponse From(Library library);
    
    IntVerbose From(EnumVerbose<LibraryPublicationCode> verbose);
    
    IntVerbose From(EnumVerbose<LibraryActivityCode> verbose);
}