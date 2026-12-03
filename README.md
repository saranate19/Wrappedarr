# Wrappedarr

A yearly recap for Jellyfin 12, in the style of a story slideshow. Every user sees their own year in movies and shows, built from your [Tracearr](https://github.com/connorgallopo/Tracearr) history.

## Features

- Total watch time, active days, and episode, show and movie counts
- First thing you watched that year
- Top 5 shows, movies, genres and devices
- Biggest binge and biggest day
- Month-by-month and around-the-clock charts
- A Wrappedarr button in the top bar of the web interface
- Each signed-in user can only request their own recap
- The Tracearr API key stays on the server

## Requirements

- Jellyfin 12.x
- Tracearr, connected to the same Jellyfin server
- A Tracearr public API key (starts with `trr_pub_`)

## Install

1. In Jellyfin open **Dashboard → Plugins → Repositories** and add:

   ```
   https://raw.githubusercontent.com/saranate19/Wrappedarr/main/manifest.json
   ```

2. Install **Wrappedarr** from the Catalog.
3. Restart Jellyfin.

## Set up

1. Open **Dashboard → Plugins → Wrappedarr**.
2. Enter your settings and save:

| Setting | What to enter |
| --- | --- |
| Tracearr URL | The address as reachable **from the Jellyfin server**, for example `http://tracearr:3000` |
| Tracearr public API key | The `trr_pub_...` key created in Tracearr under Settings |
| Show a Wrappedarr button in the top bar | On by default |

3. Reload the web page with **Ctrl+F5**.

## Use

Click the Wrappedarr button in the top bar, or open `https://your-jellyfin/Wrappedarr`. Move through the slides with **Back** and **Next** or the arrow keys. The **×** takes you back to Jellyfin.

To see another year, add it to the address: `/Wrappedarr?year=2025`

## Notes

- Only history that Tracearr has recorded or imported is counted. Tracearr can import older history from Playback Reporting or Jellystat.
- Only movies and episodes are included, not music.
- Dates and hours use the time zone of the viewer's browser.
- Recaps are cached for one hour.
- A long history can take a while to load the first time.
- The top bar button appears in browsers and clients that show the server's web interface, not in native apps such as Android TV or Swiftfin.

## Known limitations

- Early version. It has been tested against stand-ins for Jellyfin and Tracearr, not yet on a real server.
- The top bar button depends on the Jellyfin web client's layout and can break after a Jellyfin update.

## Troubleshooting

| Problem | What to try |
| --- | --- |
| No button in the top bar | Restart Jellyfin, press Ctrl+F5, and check that the button is enabled in the plugin settings. `/Wrappedarr` works without it. |
| "Wrappedarr is not set up yet" | Add the Tracearr URL and API key in the plugin settings. |
| "Could not read from Tracearr" | Check that the Jellyfin server can reach the URL and that the key is valid. The Jellyfin log has details. |
| "Tracearr has no account matching your Jellyfin user yet" | Check that Tracearr is connected to this Jellyfin server and has synced your user. |
| "Nothing to wrap" | Tracearr has no movies or episodes for you in that year. |
| Numbers look too low | Tracearr only knows what it recorded or imported. |

Something else broken? Open an issue with a screenshot, your Jellyfin and Tracearr versions, and the relevant lines from the Jellyfin log. Remove API keys before posting.

## Development

Build locally with Docker:

```sh
./build.sh
```

The DLL is written to `dist/`. For a manual install, copy it to `plugins/Wrappedarr_0.1.0.0/` in your Jellyfin data directory and restart.

To publish a release, open **Actions → release → Run workflow** and enter a four-part version such as `0.1.0.0`. The workflow builds the plugin, creates the GitHub release and updates `manifest.json`. Run `git pull` afterwards.

## Credits

Built on [Jellyfin](https://jellyfin.org) and [Tracearr](https://github.com/connorgallopo/Tracearr).
