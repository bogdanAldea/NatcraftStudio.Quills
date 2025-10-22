using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries;

public partial class LibraryService
{
    public Task<Result<Guid>> RenameFolder(Guid libraryIdGuid, Guid folderIdGuid, FolderRenameRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}