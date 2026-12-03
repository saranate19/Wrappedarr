using Jellyfin.Plugin.Wrappedarr.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Wrappedarr.Api;

[ApiController]
[Route("Wrappedarr")]
public class WrappedarrController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RecapCache _cache;
    private readonly ILogger<WrappedarrController> _logger;

    public WrappedarrController(IHttpClientFactory httpClientFactory, RecapCache cache, ILogger<WrappedarrController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>The page itself holds no user data, so it is public; the data endpoint is not.</summary>
    [HttpGet]
    [AllowAnonymous]
    public ActionResult GetPage()
    {
        var stream = typeof(Plugin).Assembly.GetManifestResourceStream("Jellyfin.Plugin.Wrappedarr.Web.wrappedarr.html");
        return stream is null ? NotFound() : File(stream, "text/html; charset=utf-8");
    }

    [HttpGet("button.js")]
    [AllowAnonymous]
    public ActionResult GetButtonScript()
    {
        var stream = typeof(Plugin).Assembly.GetManifestResourceStream("Jellyfin.Plugin.Wrappedarr.Web.button.js");
        return stream is null ? NotFound() : File(stream, "text/javascript; charset=utf-8");
    }

    /// <summary>The slide template for a year: the one made for that year, otherwise the default one.</summary>
    [HttpGet("Template")]
    [Authorize]
    public ActionResult GetTemplate([FromQuery] int? year)
    {
        var json = Plugin.Instance!.Configuration.TemplatesJson;
        if (string.IsNullOrWhiteSpace(json))
        {
            return Content("null", "application/json");
        }

        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("templates", out var list) || list.ValueKind != System.Text.Json.JsonValueKind.Array)
            {
                return Content("null", "application/json");
            }

            string? match = null, fallback = null;
            foreach (var t in list.EnumerateArray())
            {
                if (!t.TryGetProperty("year", out var y))
                {
                    continue;
                }

                if (y.ValueKind == System.Text.Json.JsonValueKind.Number && y.TryGetInt32(out var n) && n == year)
                {
                    match = t.GetRawText();
                }
                else if (y.ValueKind == System.Text.Json.JsonValueKind.String && y.GetString() == "default")
                {
                    fallback ??= t.GetRawText();
                }
            }

            return Content(match ?? fallback ?? "null", "application/json");
        }
        catch (System.Text.Json.JsonException ex)
        {
            _logger.LogWarning(ex, "Wrappedarr slide templates are not valid JSON");
            return Content("null", "application/json");
        }
    }

    /// <summary>Returns the recap of the signed-in user only. There is no user id parameter on purpose.</summary>
    [HttpGet("Data")]
    [Authorize]
    public async Task<ActionResult<object>> GetData([FromQuery] int? year, [FromQuery] string? tz, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirst("Jellyfin-UserId")?.Value, out var userId) || userId == Guid.Empty)
        {
            return Problem("Sign in as a user. API keys have no watch history.", statusCode: StatusCodes.Status400BadRequest);
        }

        var config = Plugin.Instance!.Configuration;
        if (string.IsNullOrWhiteSpace(config.TracearrUrl) || string.IsNullOrWhiteSpace(config.TracearrApiKey))
        {
            return Problem("Wrappedarr is not set up yet. An admin needs to add the Tracearr URL and API key.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        var zone = TimeZoneInfo.TryFindSystemTimeZoneById(tz ?? "UTC", out var found) ? found : TimeZoneInfo.Utc;
        var wanted = year ?? TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, zone).Year;
        if (wanted is < 2000 or > 2100)
        {
            return Problem("Invalid year.", statusCode: StatusCodes.Status400BadRequest);
        }

        var key = $"{userId:N}|{wanted}|{zone.Id}|{config.TracearrUrl}";
        if (_cache.Get(key) is { } cached)
        {
            return cached;
        }

        try
        {
            var client = new TracearrClient(_httpClientFactory.CreateClient(), config.TracearrUrl, config.TracearrApiKey);
            var user = await client.FindUserAsync(userId, ct).ConfigureAwait(false);
            if (user is null)
            {
                return Problem("Tracearr has no account matching your Jellyfin user yet.", statusCode: StatusCodes.Status404NotFound);
            }

            // Fetch a day extra on both sides; the builder trims to the local calendar year.
            var since = new DateTimeOffset(wanted, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(-1);
            var plays = await client.GetPlaysAsync(user.Value.UserId, user.Value.ServerId, since, since.AddYears(1).AddDays(2), ct).ConfigureAwait(false);
            var recap = RecapBuilder.Build(plays, wanted, zone);
            _cache.Set(key, recap);
            return recap;
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or UriFormatException or InvalidOperationException
            || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            _logger.LogError(ex, "Wrappedarr could not read from Tracearr");
            return Problem("Could not read from Tracearr. The server log has details.", statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
