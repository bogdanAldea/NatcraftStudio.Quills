using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Services;

public interface ILibraryService
{
    Task<Result<LibraryRequirementsResponse>> GetLibraryRequirementsAsync(
        Guid libraryIdGuid,
        CancellationToken cancellationToken);
    
    Task<Result<PagedLibraryResponse>> GetLibrariesAsync(
        PagedLibraryRequest request,
        CancellationToken cancellationToken);
    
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
}