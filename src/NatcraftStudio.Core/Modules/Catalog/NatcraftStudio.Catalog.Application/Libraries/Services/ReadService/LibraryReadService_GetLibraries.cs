using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.ReadService;

public partial class LibraryReadService
{
    public async Task<Result<PagedLibraryResponse>> GetLibrariesAsync(
        PagedLibraryRequest request, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}