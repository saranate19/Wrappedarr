using System.Globalization;

namespace Jellyfin.Plugin.Wrappedarr.Core;

public static class RecapBuilder
{
    public static Recap Build(IEnumerable<Play> source, int year, TimeZoneInfo zone)
    {
        var plays = source
            .Where(p => p.MediaType is "movie" or "episode")
            .Select(p => (Play: p, Local: TimeZoneInfo.ConvertTime(p.StartedAt, zone), Ms: Math.Max(0, p.DurationMs ?? 0)))
            .Where(x => x.Local.Year == year)
            .OrderBy(x => x.Local)
            .ToList();

        var movies = plays.Where(x => x.Play.MediaType == "movie").ToList();
        var episodes = plays.Where(x => x.Play.MediaType == "episode").ToList();

        var months = new long[12];
        var hours = new long[24];
        foreach (var x in plays)
        {
            months[x.Local.Month - 1] += x.Ms;
            // A play counts toward the hour in which it started.
            hours[x.Local.Hour] += x.Ms;
        }

        var topShows = Rank(episodes.Select(x => (ShowKey(x.Play), x.Play.ShowTitle ?? "Unknown show", x.Play.ShowRatingKey, x.Ms)));
        var topMovies = Rank(movies.Select(x => (MovieKey(x.Play), x.Play.Title, x.Play.RatingKey, x.Ms)));
        // A play with several genres counts fully toward each of them.
        var topGenres = Rank(plays.SelectMany(x => (x.Play.Genres ?? []).Distinct().Select(g => (g, g, (string?)null, x.Ms))));
        var topDevices = Rank(plays.Select(x => (x, Name: x.Play.Product ?? x.Play.Device))
            .Where(d => !string.IsNullOrWhiteSpace(d.Name))
            .Select(d => (d.Name!, d.Name!, (string?)null, d.x.Ms)));

        var busiest = plays.GroupBy(x => x.Local.Date)
            .Select(g => new Ranked(Day(g.Key), Minutes(g.Sum(x => x.Ms)), g.Count(), null))
            .OrderByDescending(r => r.Minutes)
            .FirstOrDefault();

        // Most distinct episodes of a single show started on one calendar day.
        var binge = episodes.GroupBy(x => (Show: ShowKey(x.Play), x.Local.Date))
            .Select(g => new Binge(
                g.First().Play.ShowTitle ?? "Unknown show",
                g.Select(x => EpisodeKey(x.Play)).Distinct().Count(),
                Day(g.Key.Date)))
            .Where(b => b.Episodes > 1)
            .OrderByDescending(b => b.Episodes)
            .FirstOrDefault();

        var first = plays.Count == 0
            ? null
            : new FirstPlay(
                plays[0].Play.ShowTitle is { Length: > 0 } show ? $"{show}: {plays[0].Play.Title}" : plays[0].Play.Title,
                Day(plays[0].Local.Date));

        return new Recap(
            year,
            Minutes(plays.Sum(x => x.Ms)),
            movies.Select(x => MovieKey(x.Play)).Distinct().Count(),
            episodes.Select(x => EpisodeKey(x.Play)).Distinct().Count(),
            episodes.Select(x => ShowKey(x.Play)).Distinct().Count(),
            plays.Select(x => x.Local.Date).Distinct().Count(),
            topShows,
            topMovies,
            topGenres,
            topDevices,
            months.Select(Minutes).ToList(),
            hours.Select(Minutes).ToList(),
            busiest,
            binge,
            first);
    }

    private static List<Ranked> Rank(IEnumerable<(string Key, string Name, string? ItemId, long Ms)> rows) =>
        rows.GroupBy(r => r.Key)
            .Select(g => (g.First().Name, Ms: g.Sum(r => r.Ms), Count: g.Count(), g.First().ItemId))
            .OrderByDescending(r => r.Ms)
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .Take(5)
            .Select(r => new Ranked(r.Name, Minutes(r.Ms), r.Count, r.ItemId))
            .ToList();

    private static string ShowKey(Play p) => p.ShowRatingKey ?? p.ShowTitle ?? "?";

    private static string MovieKey(Play p) => p.RatingKey ?? $"{p.Title}|{p.Year}";

    private static string EpisodeKey(Play p) => p.RatingKey ?? $"{p.ShowTitle}|{p.Title}";

    private static long Minutes(long ms) => (long)Math.Round(ms / 60000d);

    private static string Day(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
