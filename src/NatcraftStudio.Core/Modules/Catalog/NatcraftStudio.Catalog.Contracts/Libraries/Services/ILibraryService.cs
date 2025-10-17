using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Services;

public interface ILibraryService
{
    Task<Result<Guid>> CreateDefaultLibrary(NewLibraryRequest request, CancellationToken cancellationToken);
}