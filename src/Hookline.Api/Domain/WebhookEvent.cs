namespace Hookline.Api.Domain;

public sealed class WebhookEvent
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public required string EventType { get; init; }
    public required string Payload { get; init; }
    public string? IdempotencyKey { get; init; }
    public DateTimeOffset CreatedAt { get; private set; }
}