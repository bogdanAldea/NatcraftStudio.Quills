using NatcraftStudio.Catalog.Contracts.Libraries.Requests;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public Task<Guid> ChangeFolderPermissions(Guid libraryIdGuid, Guid folderIdGuid, IReadOnlyCollection<FolderPermissionRequest> request)
    {
        throw new NotImplementedException();
    }
}