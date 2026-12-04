namespace OrderProcessing.Infrastructure.Persistence.Outbox;

public class OutboxMessage
{
    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime? ProcessedAtUtc { get; private set; }

    public int Attempts { get; private set; }

    public string? LastError { get; private set; }

    private OutboxMessage() { }

    public OutboxMessage(
        Guid id,
        string type,
        string payload,
        DateTime occurredAtUtc)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Outbox message ID is required.");

        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Outbox message type is required.");

        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException("Outbox message payload is required.");

        Id = id;
        Type = type;
        Payload = payload;
        OccurredAtUtc = occurredAtUtc;
    }

    public void MarkProcessed(DateTime processedAtUtc)
    {
        Attempts++;
        ProcessedAtUtc = processedAtUtc;
        LastError = null;
    }

    public void MarkFailed(string error)
    {
        Attempts++;

        LastError = error.Length > 2000
            ? error[..2000]
            : error;
    }
}