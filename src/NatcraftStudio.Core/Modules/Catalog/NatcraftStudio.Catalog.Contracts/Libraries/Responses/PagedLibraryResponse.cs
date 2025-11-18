using NatcraftStudio.Core.SharedKernel.Core.Helpers.Pagination;

namespace NatcraftStudio.Catalog.Contracts.Libraries.Responses;

public record PagedLibraryResponse : PagedResult<LibraryResponse>;