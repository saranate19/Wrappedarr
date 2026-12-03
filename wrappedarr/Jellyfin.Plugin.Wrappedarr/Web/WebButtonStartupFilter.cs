using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Jellyfin.Plugin.Wrappedarr.Web;

/// <summary>
/// Adds the button script to jellyfin-web's index.html while it is served.
/// Nothing on disk is changed.
/// </summary>
public class WebButtonStartupFilter : IStartupFilter
{
    // Relative to /web/, so it also works behind a base URL.
    private const string Tag = "<script defer src=\"../Wrappedarr/button.js\"></script>";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(InjectAsync);
        next(app);
    };

    private static async Task InjectAsync(HttpContext context, RequestDelegate next)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var isIndex = path.EndsWith("/web/", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("/web/index.html", StringComparison.OrdinalIgnoreCase);
        if (!isIndex || !HttpMethods.IsGet(context.Request.Method) || Plugin.Instance?.Configuration.ShowMenuButton != true)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        // Ask for the full, uncompressed file so it can be edited.
        var headers = context.Request.Headers;
        headers.Remove("Accept-Encoding");
        headers.Remove("If-Modified-Since");
        headers.Remove("If-None-Match");
        headers.Remove("Range");

        var original = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await next(context).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = original;
        }

        var bytes = buffer.ToArray();
        if (context.Response.StatusCode == StatusCodes.Status200OK)
        {
            var html = Encoding.UTF8.GetString(bytes);
            var end = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
            if (end >= 0)
            {
                bytes = Encoding.UTF8.GetBytes(html.Insert(end, Tag));
                context.Response.ContentLength = bytes.Length;
                context.Response.Headers.Remove("ETag");
                context.Response.Headers.Remove("Last-Modified");
                context.Response.Headers.CacheControl = "no-cache";
            }
        }

        if (bytes.Length > 0)
        {
            await original.WriteAsync(bytes, context.RequestAborted).ConfigureAwait(false);
        }
    }
}
