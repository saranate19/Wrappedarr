using System.Collections.Concurrent;

namespace Jellyfin.Plugin.Wrappedarr.Core;

/// <summary>Keeps recaps for an hour so reloading the page does not refetch a year of history.</summary>
public sealed class RecapCache
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);
    private readonly ConcurrentDictionary<string, (DateTimeOffset At, Recap Value)> _items = new();

    public Recap? Get(string key) =>
        _items.TryGetValue(key, out var item) && DateTimeOffset.UtcNow - item.At < Lifetime ? item.Value : null;

    public void Set(string key, Recap value) => _items[key] = (DateTimeOffset.UtcNow, value);
}
