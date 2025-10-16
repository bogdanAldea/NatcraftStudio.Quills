using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS.Services;

public interface IApplicationCollectionService<in TRequest, TResponse>
{
    Task<Result<IReadOnlyCollection<TResponse>>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}