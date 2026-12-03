using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.Wrappedarr.Core;

public sealed class TracearrClient
{
    private const int MaxRetries = 5;

    private readonly HttpClient _http;
    private readonly string _base;
    private readonly string _apiKey;

    public TracearrClient(HttpClient http, string baseUrl, string apiKey)
    {
        _http = http;
        _base = baseUrl.Trim().TrimEnd('/') + "/api/v2/public";
        _apiKey = apiKey.Trim();
    }

    /// <summary>Finds the Tracearr identity and server that belong to a Jellyfin user id.</summary>
    public async Task<(string UserId, string ServerId)?> FindUserAsync(Guid jellyfinUserId, CancellationToken ct)
    {
        string? cursor = null;
        do
        {
            var page = await GetAsync<Page<Identity>>("/users?pageSize=100" + Cursor(cursor), ct).ConfigureAwait(false);
            foreach (var identity in page.Data)
            {
                var account = identity.Accounts.FirstOrDefault(a =>
                    Guid.TryParse(a.ExternalUserId, out var id) && id == jellyfinUserId);
                if (account is not null)
                {
                    return (identity.Id, account.ServerId);
                }
            }

            cursor = page.Meta.NextCursor;
        }
        while (cursor is not null);

        return null;
    }

    public async Task<List<Play>> GetPlaysAsync(string userId, string serverId, DateTimeOffset since, DateTimeOffset until, CancellationToken ct)
    {
        var plays = new List<Play>();
        foreach (var type in new[] { "movie", "episode" })
        {
            var query = $"/history?pageSize=100&user_id={Uri.EscapeDataString(userId)}&server_id={Uri.EscapeDataString(serverId)}"
                + $"&media_type={type}&since={Stamp(since)}&until={Stamp(until)}";
            string? cursor = null;
            do
            {
                var page = await GetAsync<Page<Play>>(query + Cursor(cursor), ct).ConfigureAwait(false);
                plays.AddRange(page.Data);
                cursor = page.Meta.NextCursor;
            }
            while (cursor is not null);
        }

        return plays;
    }

    private static string Cursor(string? cursor) => cursor is null ? string.Empty : "&cursor=" + Uri.EscapeDataString(cursor);

    private static string Stamp(DateTimeOffset t) => Uri.EscapeDataString(t.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", System.Globalization.CultureInfo.InvariantCulture));

    private async Task<T> GetAsync<T>(string path, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, _base + path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _http.SendAsync(request, ct).ConfigureAwait(false);

            // Tracearr rate-limits the public API; a long history needs many pages.
            if (response.StatusCode == HttpStatusCode.TooManyRequests && attempt < MaxRetries)
            {
                var wait = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(10);
                await Task.Delay(wait, ct).ConfigureAwait(false);
                continue;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(ct).ConfigureAwait(false)
                ?? throw new HttpRequestException("Tracearr returned an empty response.");
        }
    }

    private sealed record Page<T>
    {
        [JsonPropertyName("data")] public List<T> Data { get; init; } = [];
        [JsonPropertyName("meta")] public PageMeta Meta { get; init; } = new();
    }

    private sealed record PageMeta
    {
        [JsonPropertyName("nextCursor")] public string? NextCursor { get; init; }
    }

    private sealed record Identity
    {
        [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
        [JsonPropertyName("accounts")] public List<Account> Accounts { get; init; } = [];
    }

    private sealed record Account
    {
        [JsonPropertyName("server_id")] public string ServerId { get; init; } = string.Empty;
        [JsonPropertyName("external_user_id")] public string ExternalUserId { get; init; } = string.Empty;
    }
}
