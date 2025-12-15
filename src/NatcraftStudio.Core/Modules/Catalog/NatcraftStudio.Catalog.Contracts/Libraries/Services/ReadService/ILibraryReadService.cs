using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;

public interface ILibraryReadService
{
    Task<Result<LibraryRequirementsResponse>> GetLibraryRequirementsAsync(
        Guid libraryIdGuid,
        CancellationToken cancellationToken);
    
    Task<Result<PagedLibraryResponse>> GetLibrariesAsync(
        PagedLibraryRequest request,
        CancellationToken cancellationToken);
}