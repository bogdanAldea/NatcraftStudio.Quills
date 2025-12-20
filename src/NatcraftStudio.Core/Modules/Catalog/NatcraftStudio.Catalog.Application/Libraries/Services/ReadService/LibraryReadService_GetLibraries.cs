using Microsoft.EntityFrameworkCore;
using NatcraftStudio.Catalog.Contracts.Libraries.Requests;
using NatcraftStudio.Catalog.Contracts.Libraries.Responses;
using NatcraftStudio.Catalog.Domain.__Common;
using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.ReadService;

public partial class LibraryReadService
{
    public async Task<Result<PagedLibraryResponse>> GetLibrariesAsync(
        PagedLibraryRequest request, 
        CancellationToken cancellationToken)
    {
        var campaignId = new CampaignId(request.CampaignId);
        
        try
        {
            var libraries = _catalogDbContext.Libraries
                .Where(library => library.CampaignId == campaignId)
                .OrderBy(library => library.Name)
                .Select(library => _libraryAggregateConverter.From(library));

            var results = request is { WithCurrentPage: true, WithPageSize: true }
                ? libraries.Paginate(
                    new PagedRequest { PageSize = request.PageSize, CurrentPage = request.CurrentPage })
                : libraries;

            var result = new PagedLibraryResponse
            {
                CurrentPage = request.CurrentPage,
                PageSize = request.PageSize,
                TotalResultCount = await results.CountAsync(cancellationToken),
                Results = results.ToList()
            };
            
            return HandleSuccess(result, "Libraries successfully retrieved.");
        }
        catch (Exception e)
        {
            return HandleInternalServerError<PagedLibraryResponse>(e.Message);
        }
    }
}