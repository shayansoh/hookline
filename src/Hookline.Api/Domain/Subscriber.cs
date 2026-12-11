namespace Hookline.Api.Domain;

public sealed class Subscriber
{
    private readonly List<Subscription> _subscriptions = [];

    private Subscriber() { }

    public Subscriber(string name, string url, string secret, IEnumerable<string> eventTypes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        ArgumentNullException.ThrowIfNull(eventTypes);

        Name = name;
        Url = url;
        Secret = secret;
        ReplaceEventTypes(eventTypes);
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public string Name { get; private set; } = null!;
    public string Url { get; private set; } = null!;
    public string Secret { get; private set; } = null!;
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset CreatedAt { get; private set; }
    public int Version { get; private set; } = 1;

    public IReadOnlyCollection<Subscription> Subscriptions => _subscriptions;

    public void Update(
        string? name = null,
        string? url = null,
        bool? isActive = null,
        IEnumerable<string>? eventTypes = null)
    {
        var changed = false;

        if (name is not null && name != Name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
            changed = true;
        }

        if (url is not null && url != Url)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);
            Url = url;
            changed = true;
        }

        if (isActive is { } active && active != IsActive)
        {
            IsActive = active;
            changed = true;
        }

        if (eventTypes is not null)
        {
            changed |= ReplaceEventTypes(eventTypes);
        }

        if (changed)
        {
            Version++;
        }
    }

    private bool ReplaceEventTypes(IEnumerable<string> eventTypes)
    {
        var desired = eventTypes.ToHashSet(StringComparer.Ordinal);
        var removed = _subscriptions.RemoveAll(s => !desired.Contains(s.EventType));

        var existing = _subscriptions.Select(s => s.EventType).ToHashSet(StringComparer.Ordinal);
        var added = 0;
        foreach (var eventType in desired.Where(type => !existing.Contains(type)))
        {
            _subscriptions.Add(new Subscription(eventType));
            added++;
        }

        return removed > 0 || added > 0;
    }
}