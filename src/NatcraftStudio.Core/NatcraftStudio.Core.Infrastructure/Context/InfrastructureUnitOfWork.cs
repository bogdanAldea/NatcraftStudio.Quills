using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.Infrastructure.Context;

public class InfrastructureUnitOfWork : UnitOfWork<IInfrastructureDbContext>
{
    public InfrastructureUnitOfWork(InfrastructureDbContext context) : base(context)
    {
    }
}