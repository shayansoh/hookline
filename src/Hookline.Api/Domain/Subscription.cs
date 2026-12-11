namespace Hookline.Api.Domain;

public sealed class Subscription
{
    private Subscription() { }

    internal Subscription(string eventType) => EventType = eventType;

    public string EventType { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}