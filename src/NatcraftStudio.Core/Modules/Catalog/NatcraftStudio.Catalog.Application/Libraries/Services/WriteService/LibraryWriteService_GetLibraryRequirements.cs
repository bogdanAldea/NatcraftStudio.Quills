using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Entities;
using NatcraftStudio.Core.SharedKernel.Core.EnumMapping;
using NatcraftStudio.Core.SharedKernel.Core.Requirements;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<LibraryRequirementsResponse>> GetLibraryRequirementsAsync(
        Guid libraryIdGuid,
        CancellationToken cancellationToken)
    {
        var libraryId = new LibraryId(libraryIdGuid);
        
        var libraryToEdit = await _context.Libraries
            .SingleOrDefaultAsync(library => library.Id == libraryId, cancellationToken);

        var requirements = new LibraryRequirementsResponse
        {
            NameRequirement = GetNameRequirement(libraryToEdit),
            PrivacyRequirement = GetPrivacyRequirement(libraryToEdit),
            PublicationRequirement = GetPublicationRequirement(libraryToEdit),
            PermissionsRequirement = GetPermissionRequirement(libraryToEdit)
        };

        var result = Result<LibraryRequirementsResponse>.Success(
            Payload<LibraryRequirementsResponse>.Create(requirements, ""));
        
        return result;
    }

    private StringPropertyRequirement GetNameRequirement(Library? library)
    {
        var nameRequirement = new StringPropertyRequirement();
        
        return nameRequirement;
    }

    private CollectionPropertyRequirement<IntVerbose> GetPrivacyRequirement(Library? library)
    {
        var privacyRequirement = new CollectionPropertyRequirement<IntVerbose>();
        
        return privacyRequirement;
    }

    private CollectionPropertyRequirement<IntVerbose> GetPublicationRequirement(Library? library)
    {
        var publicationRequirement = new CollectionPropertyRequirement<IntVerbose>();
        
        return publicationRequirement;
    }

    private CollectionPropertyRequirement<IntVerbose> GetPermissionRequirement(Library? library)
    {
        var options = Library.PermissionCodes
            .Select(code => new IntVerbose { Name = code.Name, Value = (int)code.Value })
            .ToList();
        
        var permissionRequirement = new CollectionPropertyRequirement<IntVerbose>()
            .WithOptions(options);
        
        return permissionRequirement;
    }
}