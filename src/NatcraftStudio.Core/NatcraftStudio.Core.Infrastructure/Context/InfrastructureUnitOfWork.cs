using NatcraftStudio.Core.Infrastructure.Context;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Game.Dal.Contexts;

public class InfrastructureUnitOfWork : UnitOfWork<IInfrastructureDbContext>
{
    public InfrastructureUnitOfWork(InfrastructureDbContext context) : base(context)
    {
    }
}