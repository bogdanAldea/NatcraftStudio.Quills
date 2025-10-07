using MediatR;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Core.SharedKernel.Core.CQRS;

public interface IBaseCommand<TPayload> : IRequest<Result<TPayload>>;