using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.Wrappedarr.Core;

/// <summary>One play, as returned by Tracearr's GET /api/v2/public/history.</summary>
public sealed record Play
{
    [JsonPropertyName("media_type")] public string MediaType { get; init; } = string.Empty;
    [JsonPropertyName("media_title")] public string Title { get; init; } = string.Empty;
    [JsonPropertyName("show_title")] public string? ShowTitle { get; init; }
    [JsonPropertyName("year")] public int? Year { get; init; }
    [JsonPropertyName("duration_ms")] public long? DurationMs { get; init; }
    [JsonPropertyName("started_at")] public DateTimeOffset StartedAt { get; init; }
    [JsonPropertyName("rating_key")] public string? RatingKey { get; init; }
    [JsonPropertyName("grandparent_rating_key")] public string? ShowRatingKey { get; init; }
    [JsonPropertyName("genres")] public List<string>? Genres { get; init; }
    [JsonPropertyName("device")] public string? Device { get; init; }
    [JsonPropertyName("product")] public string? Product { get; init; }
}

public sealed record Ranked(string Name, long Minutes, int Plays, string? ItemId);

public sealed record Binge(string Show, int Episodes, string Date);

public sealed record FirstPlay(string Title, string Date);

public sealed record Recap(
    int Year,
    long TotalMinutes,
    int Movies,
    int Episodes,
    int Shows,
    int ActiveDays,
    IReadOnlyList<Ranked> TopShows,
    IReadOnlyList<Ranked> TopMovies,
    IReadOnlyList<Ranked> TopGenres,
    IReadOnlyList<Ranked> TopDevices,
    IReadOnlyList<long> MinutesByMonth,
    IReadOnlyList<long> MinutesByHour,
    Ranked? BusiestDay,
    Binge? LongestBinge,
    FirstPlay? First);
