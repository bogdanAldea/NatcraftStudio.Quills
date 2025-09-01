using MediatR;
using NatcraftStudio.SharedKernel.Core.Patterns.Results;

namespace NatcraftStudio.SharedKernel.Core.CQRS;

public interface IBaseCommand<TPayload> : IRequest<Result<TPayload>>;