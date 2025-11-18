using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.System.Application.__Common;

namespace NatcraftStudio.System.Dal.Contexts;

public class SystemUnitOfWork : BaseUnitOfWork, ISystemUnitOfWork
{
    public SystemUnitOfWork(SystemDbContext context) : base(context)
    {
    }
}