using MediatR;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS;

public interface IBaseQuery<TPayload> : IRequest<Result<TPayload>>;
public interface IBaseCollectionQuery<TPayload> : IRequest<Result<IReadOnlyCollection<TPayload>>>;