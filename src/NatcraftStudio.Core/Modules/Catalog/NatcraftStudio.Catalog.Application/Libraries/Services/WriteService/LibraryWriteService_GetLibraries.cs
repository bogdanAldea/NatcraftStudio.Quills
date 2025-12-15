using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Catalog.Domain.Libraries.Enums;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.WriteService;

public partial class LibraryWriteService
{
    public async Task<Result<PagedLibraryResponse>> GetLibrariesAsync(
        PagedLibraryRequest request, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(request.CampaignId);

        var libraries = _context.Libraries
            .AsNoTracking()
            .Where(library => library.CampaignId == campaignId)
            .Where(library => library.LibraryPublicationCode == LibraryPublicationCode.ToPublished)
            .Where(library => library.ActivityCode == LibraryActivityCode.Active)
            .Select(library => _libraryConverter.From(library));

        var result = new PagedLibraryResponse
        {
            CurrentPage = request.CurrentPage,
            PageSize = request.PageSize,
            TotalResultCount = await libraries.CountAsync(cancellationToken),
            Results = libraries.Paginate(
                    withPage: request.WithCurrentPage,
                    withPageSize: request.WithPageSize,
                    page: request.CurrentPage,
                    pageSize: request.PageSize)
                .ToList()
        };
        
        return HandleSuccess(result, "Libraries successfully retrieved");
    }
}