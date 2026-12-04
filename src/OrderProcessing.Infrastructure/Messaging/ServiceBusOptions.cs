using OrderProcessing.Contracts;

namespace OrderProcessing.Infrastructure.Messaging;

public class ServiceBusOptions
{
    public const string SectionName = "ServiceBus";

    public string? ConnectionString { get; set; }

    public string TopicName { get; set; } = MessagingNames.OrderEventsTopic;

    public int BatchSize { get; set; } = 20;

    public int PollIntervalSeconds { get; set; } = 2;

    public int MaxAttempts { get; set; } = 10;
}