using NatcraftStudio.Catalog.Application.__Common.Contexts;
using NatcraftStudio.Catalog.Application.Assets.Converters.Composite;
using NatcraftStudio.Catalog.Application.Assets.Validators.Composite;
using NatcraftStudio.Catalog.Contracts.Assets.Services;
using NatcraftStudio.Catalog.Domain.Assets.Repositories;
using NatcraftStudio.Core.SharedKernel.Core.DomainValidation;
using NatcraftStudio.Core.SharedKernel.Core.Results;
using NatcraftStudio.Core.SharedKernel.Core.Services.ImageStorage.Abstractions;
using NatcraftStudio.Core.SharedKernel.Core.Services.UserSession;

namespace NatcraftStudio.Catalog.Application.Assets.Services.WriteService;

public partial class AssetWriteService : IAssetWriteService
{
    private readonly IAssetAggregateValidator _assetAggregateValidator;
    private readonly IAssetAggregateConverter _assetAggregateConverter;
    private readonly IAssetRepository _assetRepository;
    private readonly IUserSessionService _userSessionService;
    private readonly IFileStorageService _fileStorageService;
    private readonly ICatalogDbContext _catalogDbContext;
    private readonly ICatalogUnitOfWork _catalogUnitOfWork;

    public AssetWriteService(
        IAssetAggregateValidator assetAggregateValidator, 
        IAssetAggregateConverter assetAggregateConverter, 
        IAssetRepository assetRepository, 
        IUserSessionService userSessionService, 
        IFileStorageService fileStorageService, 
        ICatalogDbContext catalogDbContext, 
        ICatalogUnitOfWork catalogUnitOfWork)
    {
        _assetAggregateValidator = assetAggregateValidator;
        _assetAggregateConverter = assetAggregateConverter;
        _assetRepository = assetRepository;
        _userSessionService = userSessionService;
        _fileStorageService = fileStorageService;
        _catalogDbContext = catalogDbContext;
        _catalogUnitOfWork = catalogUnitOfWork;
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

    private Result<T> HandleInternalServerError<T>(Exception exception)
    {
        return Result<T>.Failure(Error.InternalServerError(exception.Message, exception));
    }

    private Result<T> HandleValidationFailed<T>(DomainInvariantException exception)
    {
        return Result<T>.Failure(Error.ValidationError(exception.Message, exception));
    }
}