namespace Hookline.Api.Domain;

public sealed class Subscriber
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public required string Name { get; set; }
    public required string Url { get; set; }
    public required string Secret { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; private set; }
}