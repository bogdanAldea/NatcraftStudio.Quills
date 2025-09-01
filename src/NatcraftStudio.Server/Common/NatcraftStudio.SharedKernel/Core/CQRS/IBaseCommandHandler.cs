using MediatR;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.SharedKernel.Core.CQRS;

public interface IBaseCommandHandler<in TCommand, TPayload> : IRequestHandler<TCommand, Result<TPayload>>
    where TCommand : IBaseCommand<TPayload>;