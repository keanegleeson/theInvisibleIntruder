"""Downloads MPFB and the CC0 MakeHuman asset packs used to build the cast."""
import pathlib
import re
import time
import urllib.parse
import urllib.request

OUT = pathlib.Path(__file__).resolve().parent / "_work" / "packs"
OUT.mkdir(parents=True, exist_ok=True)
UA = {"User-Agent": "TheInvisibleIntruder-fanproject/1.0"}
DOCS = "https://static.makehumancommunity.org/assets/assetpacks/"
MPFB = ("https://extensions.blender.org/download/sha256:"
        "c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad/add-on-mpfb-v2.0.18.zip")
PACKS = ["makehuman_system_assets", "visemes02", "faceunits01", "skins01", "skins02", "hair01",
         "eyebrows01", "eyelashes01", "dress01", "shirts01", "skirts01", "suits01", "pants01",
         "shoes01", "glasses01", "bodyparts05"]


def get(url, attempts=6):
    for attempt in range(attempts):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=90) as response:
                return response.read()
        except Exception as error:
            print(f"  retry {attempt + 1}: {error}", flush=True)
            time.sleep(2 + attempt * 3)
    return None


def save(name, url):
    path = OUT / f"{name}.zip"
    if path.exists() and path.stat().st_size > 1000:
        print(f"{name}: cached")
        return
    data = get(url)
    if data is None or data[:2] != b"PK":
        print(f"{name}: FAILED {url}", flush=True)
        return
    path.write_bytes(data)
    print(f"{name}: {len(data) / 1e6:.1f} MB", flush=True)


save("mpfb", MPFB)
for pack in PACKS:
    if (OUT / f"{pack}.zip").exists():
        print(f"{pack}: cached")
        continue
    page = get(DOCS + pack + ".html")
    links = re.findall(r'href="?([^"\s>]+\.zip)', page.decode("utf8", "replace")) if page else []
    if not links:
        print(f"{pack}: no link found", flush=True)
        continue
    save(pack, urllib.parse.urljoin(DOCS, links[0]))
