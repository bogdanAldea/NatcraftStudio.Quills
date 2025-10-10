namespace NatcraftStudio.Core.SharedKernel.Core.Outbox;

public interface IOutboxReader
{
    Task<int> ExecuteAsync(CancellationToken cancellationToken);
}