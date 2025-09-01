using MediatR;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.SharedKernel.Core.CQRS;

public interface IBaseQueryHandler<in TQuery, TPayload> : IRequestHandler<TQuery, Result<TPayload>>
    where TQuery : IBaseQuery<TPayload>?;
    
public interface IBaseCollectionQueryHandler<in TQuery, TPayload> : IRequestHandler<TQuery, Result<IReadOnlyCollection<TPayload>>>
    where TQuery : IBaseCollectionQuery<TPayload>;