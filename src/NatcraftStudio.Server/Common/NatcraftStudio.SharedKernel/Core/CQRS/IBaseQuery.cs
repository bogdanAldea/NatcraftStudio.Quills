using MediatR;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.SharedKernel.Core.CQRS;

public interface IBaseQuery<TPayload> : IRequest<Result<TPayload>>;
public interface IBaseCollectionQuery<TPayload> : IRequest<Result<IReadOnlyCollection<TPayload>>>;