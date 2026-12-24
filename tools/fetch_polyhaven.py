"""Downloads the CC0 Poly Haven models, textures and skies used by the pre-rendered rooms.

python tools/fetch_polyhaven.py            downloads everything listed below
python tools/fetch_polyhaven.py --search wood plank   lists matching texture ids
"""
import concurrent.futures
import json
import pathlib
import sys
import time
import urllib.request

OUT = pathlib.Path(__file__).resolve().parent / "_work" / "polyhaven"
UA = {"User-Agent": "TheInvisibleIntruder-fanproject/1.0"}

MODELS = """vintage_telephone_wall_clock mantel_clock_01 vintage_radio_transceiver desk_lamp_arm_01 vintage_oil_lamp
Rockingchair_01 painted_wooden_bench wooden_bookshelf_worn vintage_cabinet_01 drawer_cabinet
hanging_picture_frame_01 hanging_picture_frame_02 fancy_picture_frame_01 fishermans_hat life_jacket lifebuoy
vintage_suitcase wicker_basket_01 potted_plant_01 potted_plant_02 book_encyclopedia_set_01 decorative_book_set_01
brass_vase_01 lambis_shell binder_notebook office_notepads stationery_supplies wooden_lantern_01 Lantern_01
barrel_stove round_wooden_table_01 WoodenChair_01 vintage_binocular postcard_set_01 tea_set_01
dutch_ship_medium modular_wooden_pier pine_tree_01 fir_tree_01 caged_hanging_light throw_pillows_01
CashRegister_01 wall_clock vintage_electric_kettle standing_picture_frame_01""".split()
TEXTURES = "wood_planks_dirt brown_planks_03 wood_cabinet_worn_long dark_wooden_planks wood_floor_deck old_wood_floor wood_table_001 fabric_pattern_07".split()
SKIES = "lakeside_sunrise lake_pier the_sky_is_on_fire".split()


def get(url, attempts=6):
    for attempt in range(attempts):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=120) as response:
                return response.read()
        except Exception as error:
            last = error
            time.sleep(1.5 + attempt * 2)
    raise RuntimeError(f"{url}: {last}")


def write(path, url):
    if not path.exists():
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(get(url))


def fetch(kind, asset):
    try:
        files = json.loads(get(f"https://api.polyhaven.com/files/{asset}"))
        if kind == "hdri":
            write(OUT / "skies" / f"{asset}.hdr", files["hdri"]["4k"]["hdr"]["url"])
        else:
            entry = files["blend"]["2k" if kind == "texture" else "1k"]["blend"]
            folder = OUT / (kind + "s") / asset
            write(folder / f"{asset}.blend", entry["url"])
            for relative, item in entry.get("include", {}).items():
                write(folder / relative, item["url"])
        return f"ok {asset}"
    except Exception as error:
        return f"FAIL {kind} {asset}: {error!r}"


if "--search" in sys.argv:
    words = sys.argv[sys.argv.index("--search") + 1:]
    for kind in ("textures", "hdris"):
        listing = json.loads(get(f"https://api.polyhaven.com/assets?t={kind}"))
        print(kind, " ".join(k for k in listing if any(w in k.lower() for w in words)))
    sys.exit()

jobs = [("model", m) for m in MODELS] + [("texture", t) for t in TEXTURES] + [("hdri", s) for s in SKIES]
with concurrent.futures.ThreadPoolExecutor(6) as pool:
    results = list(pool.map(lambda job: fetch(*job), jobs))
print("\n".join(r for r in results if not r.startswith("ok")))
print(sum(r.startswith("ok") for r in results), "of", len(results), "assets ready")
