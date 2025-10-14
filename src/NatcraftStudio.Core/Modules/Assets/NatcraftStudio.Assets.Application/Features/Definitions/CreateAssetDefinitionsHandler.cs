using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Assets.Application.Features.Definitions;

public class CreateAssetDefinitionsHandler : IBaseCommandHandler<CreateAssetDefinitionsCommand, IReadOnlyList<Guid>>
{
    public Task<Result<IReadOnlyList<Guid>>> Handle(CreateAssetDefinitionsCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}