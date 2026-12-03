using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.Wrappedarr.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public string TracearrUrl { get; set; } = string.Empty;

    public string TracearrApiKey { get; set; } = string.Empty;

    public bool ShowMenuButton { get; set; } = true;
}
