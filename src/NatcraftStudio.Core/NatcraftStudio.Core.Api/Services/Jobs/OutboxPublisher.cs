using NatcraftStudio.Core.SharedKernel.Core.Outbox;

namespace NatcraftStudio.Core.Api.Services.Jobs;

public class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<OutboxPublisher> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);
    private int _isRunning = 0;

    public OutboxPublisher(IServiceProvider services, ILogger<OutboxPublisher> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OutboxPump started.");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // prevent overlap if a previous tick is still busy
                if (Interlocked.Exchange(ref _isRunning, 1) == 0)
                {
                    using var scope = _services.CreateScope();
                    var reader = scope.ServiceProvider.GetRequiredService<IOutboxReader>();

                    var count = await reader.ExecuteAsync(stoppingToken);

                    // optional: if you want to drain quickly when there’s backlog,
                    // you could skip the delay when count > 0.
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // normal shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OutboxPublisher tick failed.");
            }
            finally
            {
                // release the overlap guard
                Interlocked.Exchange(ref _isRunning, 0);
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("OutboxPublisher stopped.");
    }
}