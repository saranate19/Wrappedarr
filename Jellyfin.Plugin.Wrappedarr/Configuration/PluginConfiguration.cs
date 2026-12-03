using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.Wrappedarr.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public string TracearrUrl { get; set; } = string.Empty;

    public string TracearrApiKey { get; set; } = string.Empty;

    public bool ShowMenuButton { get; set; } = true;

    /// <summary>Slide templates as JSON: {"templates":[{"year":"default"|2026,"style":"aurora","slides":[...]}]}.</summary>
    public string TemplatesJson { get; set; } = string.Empty;
}
