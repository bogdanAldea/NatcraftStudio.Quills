using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

public abstract class BaseUnitOfWork : IUnitOfWork
{
    private readonly CoreContext _context;

    public BaseUnitOfWork(CoreContext context)
    {
        _context = context;
        Console.WriteLine($"UOW ctx: {context.GetHashCode()}");
    }
    
    public async Task BeginTransactionAsync(CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database.CurrentTransaction.CommitAsync(cancellationToken);
        }
    }

    public async Task RollBackTransactionAsync(CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction != null)
        {
            await _context.Database.CurrentTransaction.RollbackAsync(cancellationToken);
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}

public class TestUnitOfWok : BaseUnitOfWork
{
    public TestUnitOfWok(CoreContext context) : base(context)
    {
    }
}

public abstract class UnitOfWork<TDb> : BaseUnitOfWork
    where TDb : CoreContext
{
    protected UnitOfWork(TDb context) : base(context)
    {
    }
}