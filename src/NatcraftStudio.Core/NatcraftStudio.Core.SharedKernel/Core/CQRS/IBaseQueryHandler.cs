using MediatR;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS;

public interface IBaseQueryHandler<in TQuery, TPayload> : IRequestHandler<TQuery, Result<TPayload>>
    where TQuery : IBaseQuery<TPayload>;
    
public interface IBaseCollectionQueryHandler<in TQuery, TPayload> : IRequestHandler<TQuery, Result<IReadOnlyCollection<TPayload>>>
    where TQuery : IBaseCollectionQuery<TPayload>;