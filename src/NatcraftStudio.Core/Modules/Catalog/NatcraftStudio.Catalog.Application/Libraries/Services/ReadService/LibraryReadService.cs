using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Application.Libraries.Converters.Composite;
using NatcraftStudio.Catalog.Contracts.Libraries.Services.ReadService;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Catalog.Application.Libraries.Services.ReadService;

public partial class LibraryReadService : ILibraryReadService
{
    private readonly ICatalogDbContext _catalogDbContext;
    private readonly ILibraryAggregateConverter _libraryAggregateConverter;

    public LibraryReadService(
        ICatalogDbContext catalogDbContext, 
        ILibraryAggregateConverter libraryAggregateConverter)
    {
        _catalogDbContext = catalogDbContext;
        _libraryAggregateConverter = libraryAggregateConverter;
    }
    
    private Result<T> HandleSuccess<T>(T value, string message)
    {
        return Result<T>.Success(
            Payload<T>.Create(value, message));
    }
    
    private Result<T> HandleNotFoundFailure<T>(string message)
    {
        return Result<T>.Failure(Error.NotFoundError(message));
    }

    private Result<T> HandleInternalServerError<T>(string message)
    {
        return Result<T>.Failure(Error.InternalServerError(message));
    }
}