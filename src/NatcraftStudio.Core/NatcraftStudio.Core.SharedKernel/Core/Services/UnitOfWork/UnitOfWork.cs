using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;

public abstract class BaseUnitOfWork
{
    private readonly AbstractDbContext _context;

    public BaseUnitOfWork(AbstractDbContext context)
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

public abstract class UnitOfWork<TDb> : BaseUnitOfWork
    where TDb : class
{
    protected UnitOfWork(AbstractDbContext context) : base(context)
    {
    }
}