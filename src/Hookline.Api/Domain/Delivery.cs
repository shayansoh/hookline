namespace Hookline.Api.Domain;

public sealed class Delivery
{
    private readonly List<DeliveryAttempt> _attempts = [];

    private Delivery() { }

    public Delivery(Guid eventId, Guid subscriberId, DateTimeOffset firstAttemptAt)
    {
        EventId = eventId;
        SubscriberId = subscriberId;
        NextAttemptAt = firstAttemptAt;
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid EventId { get; private set; }
    public WebhookEvent Event { get; private set; } = null!;
    public Guid SubscriberId { get; private set; }
    public Subscriber Subscriber { get; private set; } = null!;

    public DeliveryStatus Status { get; private set; } = DeliveryStatus.Pending;
    public int AttemptCount { get; private set; }
    public DateTimeOffset? NextAttemptAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public IReadOnlyList<DeliveryAttempt> Attempts => _attempts;
}