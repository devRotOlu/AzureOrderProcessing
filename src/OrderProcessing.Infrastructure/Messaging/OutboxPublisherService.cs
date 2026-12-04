using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderProcessing.Infrastructure.Persistence;

namespace OrderProcessing.Infrastructure.Messaging;

public sealed class OutboxPublisherService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ServiceBusClient _client;
    private readonly ServiceBusOptions _options;
    private readonly ILogger<OutboxPublisherService> _logger;

    public OutboxPublisherService(
        IServiceScopeFactory scopeFactory,
        ServiceBusClient client,
        IOptions<ServiceBusOptions> options,
        ILogger<OutboxPublisherService> logger)
    {
        _scopeFactory = scopeFactory;
        _client = client;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var sender = _client.CreateSender(_options.TopicName);

        var pollInterval = TimeSpan.FromSeconds(_options.PollIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            var moreWaiting = false;

            try
            {
                moreWaiting = await PublishBatchAsync(sender, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox publishing cycle failed.");
            }

            if (!moreWaiting)
            {
                try
                {
                    await Task.Delay(pollInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }

    private async Task<bool> PublishBatchAsync(
        ServiceBusSender sender,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<OrderProcessingDbContext>();

        var pending = await context.OutboxMessages
            .Where(m => m.ProcessedAtUtc == null
                        && m.Attempts < _options.MaxAttempts)
            .OrderBy(m => m.OccurredAtUtc)
            .Take(_options.BatchSize)
            .ToListAsync(cancellationToken);

        if (pending.Count == 0)
            return false;

        var anyFailed = false;

        try
        {
            foreach (var message in pending)
            {
                try
                {
                    await sender.SendMessageAsync(
                        new ServiceBusMessage(message.Payload)
                        {
                            MessageId = message.Id.ToString(),
                            Subject = message.Type,
                            ContentType = "application/json"
                        },
                        cancellationToken);

                    message.MarkProcessed(DateTime.UtcNow);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    anyFailed = true;
                    message.MarkFailed(ex.Message);

                    _logger.LogWarning(
                        ex,
                        "Failed to publish outbox message {MessageId} ({Type}), attempt {Attempt}.",
                        message.Id,
                        message.Type,
                        message.Attempts);
                }
            }
        }
        finally
        {
            await context.SaveChangesAsync(CancellationToken.None);
        }

        return !anyFailed && pending.Count == _options.BatchSize;
    }
}