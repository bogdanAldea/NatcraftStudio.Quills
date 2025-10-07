using MediatR;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS;

public interface IBaseCommandHandler<in TCommand, TPayload> : IRequestHandler<TCommand, Result<TPayload>>
    where TCommand : IBaseCommand<TPayload>;