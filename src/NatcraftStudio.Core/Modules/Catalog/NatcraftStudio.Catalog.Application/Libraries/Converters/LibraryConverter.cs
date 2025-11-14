using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;

namespace NatcraftStudio.Catalog.Application.Libraries.Converters;

public class LibraryConverter : ILibraryConverter
{
    public LibraryResponse From(Library library)
    {
        var publication = Library.PublicationCodes
            .Single(code => code.Value == library.LibraryPublicationCode);
        
        var activity = Library.ActivityCodes
            .Single(code => code.Value == library.ActivityCode);

        return new LibraryResponse
        {
            Id = library.Id.Value,
            CampaignId = library.CampaignId.Value,
            Name = library.Name,
            Publication = From(publication),
            Activity = From(activity)
        };
    }

    public IntVerbose From(EnumVerbose<LibraryPublicationCode> verbose)
    {
        return new IntVerbose
        {
            Name = verbose.Name,
            Value = (int)verbose.Value
        };
    }

    public IntVerbose From(EnumVerbose<LibraryActivityCode> verbose)
    {
        return new IntVerbose
        {
            Name = verbose.Name,
            Value = (int)verbose.Value
        };
    }
}