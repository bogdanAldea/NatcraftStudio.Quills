using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;
using NatcraftStudio.Game.Application.__Common.Contexts;

namespace NatcraftStudio.Game.Dal.Contexts;

public class GameUnitOfWork : BaseUnitOfWork, IGameUnitOfWork
{
    public GameUnitOfWork(GameDbContext context) : base(context)
    {
        Console.WriteLine($"GameDbContext unit of work : {base.GetHashCode()}");
    }
}