using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.ReadService;

public partial class LibraryReadService
{
    public async Task<Result<LibraryRequirementsResponse>> GetLibraryRequirementsAsync(
        Guid libraryIdGuid, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}