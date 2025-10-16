using System.Text.Json;
using MassTransit;
using NatcraftStudio.Core.SharedKernel.Core.Outbox;
using NatcraftStudio.Core.SharedKernel.Core.Services.EventDispatcher;
using NatcraftStudio.Core.SharedKernel.Core.Services.UnitOfWork;
using NatcraftStudio.Core.SharedKernel.DataAccess.Contexts;

namespace NatcraftStudio.Core.Infrastructure.Outbox;

public class OutboxReader : IOutboxReader
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IInfrastructureDbContext _infrastructureDbContext;
    private readonly UnitOfWork<IInfrastructureDbContext> _unitOfWork;
    
    private const int BatchSize = 10;

    public OutboxReader(
        IPublishEndpoint publishEndpoint, 
        IInfrastructureDbContext infrastructureDbContext,
        UnitOfWork<IInfrastructureDbContext> unitOfWork)
    {
        _publishEndpoint = publishEndpoint;
        _infrastructureDbContext = infrastructureDbContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> ExecuteAsync(CancellationToken cancellationToken)
    {
        var messages = await GetOutboxMessages(cancellationToken);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        foreach (var message in messages )
        {
            try
            {
                var @event = GetValidatedDeserializedMessagePayload(message);
                await HandleMessagePublish(message, @event, cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            
            catch (Exception exception)
            {
                await HandleMessageFailed(message, exception, cancellationToken);
                await _unitOfWork.RollBackTransactionAsync(cancellationToken);
            }
        }
        
        return messages.Count;
    }
    
    private async Task<IReadOnlyList<OutboxMessage>> GetOutboxMessages(CancellationToken cancellationToken)
    {
        return await _infrastructureDbContext.GetUnprocessedOutboxMessages(BatchSize, cancellationToken);
    }
    
    private IEventMessage GetValidatedDeserializedMessagePayload(OutboxMessage message)
    {
        var type = Type.GetType(message.MessageType, throwOnError: true)!;
        var @event = (IEventMessage?)JsonSerializer.Deserialize(message.Payload, type);
        
        if (@event == null)
            throw new InvalidOperationException($"Could not deserialize payload for message {message.Id}");
        
        return @event;
    }
    
    private async Task HandleMessagePublish(OutboxMessage message, object @event, CancellationToken cancellationToken)
    {
        message.Status = OutboxStatus.Processed;
        message.ProcessedOnDate = DateTime.UtcNow;
        
        await _publishEndpoint.Publish(@event, cancellationToken);
        await _infrastructureDbContext.SaveAsync(cancellationToken);
    }
    
    private async Task HandleMessageFailed(OutboxMessage message, Exception exception, CancellationToken cancellationToken)
    {
        message.Status = OutboxStatus.Failed;
        message.ProcessedOnDate = DateTime.UtcNow;
        message.Error = exception.ToString();
        
        await _infrastructureDbContext.SaveAsync(cancellationToken);
    }
}