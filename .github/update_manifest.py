"""Adds one release to manifest.json, the file Jellyfin reads as a plugin repository."""
import datetime
import hashlib
import json
import os
import pathlib
import sys

version, zip_path = sys.argv[1], pathlib.Path(sys.argv[2])
repo = os.environ["GITHUB_REPOSITORY"]  # owner/name, set by GitHub Actions
manifest = pathlib.Path("manifest.json")

if manifest.exists():
    data = json.loads(manifest.read_text())
else:
    data = [{
        "guid": "e29324d6-2055-4b29-9648-e6fa6bfc9ee1",
        "name": "Wrappedarr",
        "overview": "Yearly recap from Tracearr history",
        "description": "A yearly recap of what each user watched, using Tracearr history.",
        "owner": repo.split("/")[0],
        "category": "General",
        "versions": [],
    }]

entry = {
    "version": version,
    "changelog": f"Release {version}",
    "targetAbi": "12.0.0.0",
    "sourceUrl": f"https://github.com/{repo}/releases/download/v{version}/{zip_path.name}",
    "checksum": hashlib.md5(zip_path.read_bytes()).hexdigest(),
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
}
others = [v for v in data[0]["versions"] if v["version"] != version]
data[0]["versions"] = [entry] + others
manifest.write_text(json.dumps(data, indent=2) + "\n")
