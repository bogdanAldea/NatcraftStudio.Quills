namespace NatcraftStudio.Core.SharedKernel.Core.Services.TransactionManager;

public interface ITransactionManager
{
    public Task BeginTransactionAsync(CancellationToken cancellationToken);
    public Task CommitTransactionAsync(CancellationToken cancellationToken);
    public Task RollBackTransactionAsync(CancellationToken cancellationToken);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}