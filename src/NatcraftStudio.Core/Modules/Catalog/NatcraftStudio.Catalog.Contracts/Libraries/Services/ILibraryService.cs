using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Services;

public interface ILibraryService
{
    Task<Result<Guid>> CreateDefaultLibrary(
        LibraryRequest request, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> CreateLibrary(
        LibraryRequest request, 
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> UpdateLibrary(
        Guid libraryIdGuid,
        LibraryRequest request, 
        CancellationToken cancellationToken);

    Task<Result<bool>> DeleteLibrary(
        Guid libraryIdGuid,
        CancellationToken cancellationToken);

    Task<Result<Guid>> ChangeActivityCode(
        Guid libraryIdGuid,
        LibraryActivityRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> AddFolder(
        Guid libraryIdGuid,
        FolderRequest request,
        CancellationToken cancellationToken);
    
    Task<Result<Guid>> UpdateFolder(
        Guid libraryIdGuid,
        Guid folderIdGuid,
        FolderRequest request,
        CancellationToken cancellationToken);

    Task<Result<bool>> DeleteFolder(
        Guid libraryIdGuid,
        Guid folderIdGuid,
        CancellationToken cancellationToken);
}