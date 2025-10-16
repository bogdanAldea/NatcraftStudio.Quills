using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS.Services;

public interface IApplicationService<in TRequest, TResponse>
{
    Task<Result<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}