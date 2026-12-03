# Wrappedarr for Jellyfin

A yearly recap of movies and shows for each user, built from Tracearr history.

## Requirements
- Jellyfin 12.x
- Tracearr connected to that Jellyfin server, with a public API key (`trr_pub_...`)

## Publish on GitHub
1. Create an empty **public** repository, then from this folder:
   `git init -b main && git add . && git commit -m "Wrappedarr plugin" && git remote add origin https://github.com/YOU/REPO.git && git push -u origin main`
2. On GitHub: Actions > release > Run workflow, version `0.1.0.0`.
3. In Jellyfin: Dashboard > Plugins > Repositories, add
   `https://raw.githubusercontent.com/YOU/REPO/main/manifest.json`
4. Install Wrappedarr from the Catalog and restart Jellyfin.

For an update, push your changes and run the workflow with a higher version.
Run `git pull` before your next change, because the workflow commits `manifest.json`.

## Build locally
Run `./build.sh` (needs Docker), or push to GitHub and download the artifact from the `build` workflow.

## Manual install
1. Create `plugins/Wrappedarr_0.1.0.0/` in your Jellyfin data directory (`/config/plugins/` in most Docker setups).
2. Copy `dist/Jellyfin.Plugin.Wrappedarr.dll` into it and restart Jellyfin.
3. Dashboard > Plugins > Wrappedarr: enter the Tracearr URL and API key.
4. Users click the Wrappedarr button in the top bar, or open `https://your-jellyfin/Wrappedarr` (add `?year=2025` for another year).

## Notes
- A Wrappedarr button is added to the top bar of the web interface (can be turned off in the plugin settings). It appears in browsers and clients that show the server's web interface, not in native apps such as Android TV or Swiftfin.
- Each signed-in user can only request their own recap.
- Recaps are cached for one hour.
- Dates and hours use the viewer's browser time zone.
- Only history that Tracearr has (recorded or imported) is counted.
