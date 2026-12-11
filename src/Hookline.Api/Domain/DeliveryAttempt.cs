namespace Hookline.Api.Domain;

public sealed class DeliveryAttempt
{
    public long Id { get; private set; }
    public required Guid DeliveryId { get; init; }
    public required int AttemptNumber { get; init; }
    public required DateTimeOffset AttemptedAt { get; init; }
    public required int DurationMs { get; init; }
    public required bool Succeeded { get; init; }
    public int? ResponseStatusCode { get; init; }
    public string? Error { get; init; }
}