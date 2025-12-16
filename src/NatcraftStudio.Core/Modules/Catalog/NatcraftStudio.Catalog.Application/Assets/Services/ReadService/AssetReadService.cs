using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Application.Assets.Converters.Composite;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Catalog.Application.Assets.Services.ReadService;

public partial class AssetReadService : IAssetReadService
{
    private readonly ICatalogDbContext _catalogDbContext;
    private readonly IUserSessionService _userSessionService;
    private readonly IAssetAggregateConverter _assetAggregateConverter;
    private readonly IFileStorageService _fileStorageService;

    public AssetReadService(
        ICatalogDbContext catalogDbContext, 
        IUserSessionService userSessionService, 
        IAssetAggregateConverter assetAggregateConverter, 
        IFileStorageService fileStorageService)
    {
        _catalogDbContext = catalogDbContext;
        _userSessionService = userSessionService;
        _assetAggregateConverter = assetAggregateConverter;
        _fileStorageService = fileStorageService;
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