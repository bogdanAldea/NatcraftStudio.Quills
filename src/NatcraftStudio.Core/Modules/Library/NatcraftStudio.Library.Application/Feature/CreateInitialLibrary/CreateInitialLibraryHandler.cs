using NatcraftStudio.Core.SharedKernel.Core.CQRS;
using NatcraftStudio.Core.SharedKernel.Core.Results;

namespace NatcraftStudio.Library.Application.Feature.CreateInitialLibrary;

public class CreateInitialLibraryHandler : IBaseCommandHandler<CreateInitialLibraryCommand, Guid>
{
    public Task<Result<Guid>> Handle(CreateInitialLibraryCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}