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
CashRegister_01 wall_clock vintage_electric_kettle standing_picture_frame_01
Chandelier_02 lantern_chandelier_01 brass_candleholders brass_diya_lantern brass_goblets brass_vase_02 brass_vase_03 Ottoman_01
chinese_screen_panels treasure_chest ornate_mirror_01 GothicCabinet_01 painted_wooden_chair_01 dining_chair_02 wooden_crate_01 wooden_crate_02
old_military_crate vintage_wooden_drawer_01 Megaphone_01 portable_generator wooden_barrels_01 wooden_ladder tree_small_02 fern_02
grass_medium_01 folding_wooden_stool marble_bust_01 antique_ceramic_vase_01 filmstrip_projector_8mm wooden_stool_01 metal_toolbox
hand_truck wooden_candlestick vintage_flashlight magnifying_glass_01 shrub_03 side_table_01 old_military_compressor wooden_table_02
throw_pillows_01 bull_head wooden_picnic_table round_wooden_table_02 cardboard_box_01 clipboard
horse_statue_01 wooden_bucket_01 wooden_bucket_02 spinning_wheel_01 rusted_spade_01 picke_dirty_01 jug_01 rubber_boots wooden_ladder_02 vintage_day_bed
wine_barrel_01 metal_jerrycan wooden_axe wooden_picnic_table Shelf_01 painted_wooden_sofa WoodenTable_01 metal_jug painted_wooden_nightstand
vintage_grandfather_clock_01 ArmChair_01 Sofa_01 kite_shield large_castle_door large_iron_gate cannon_01 old_bed_frame
chemistry_set vintage_microscope wooden_display_shelves_01 painted_wooden_shelves hand_plane_no4""".split()
TEXTURES = "wood_planks_dirt brown_planks_03 wood_cabinet_worn_long dark_wooden_planks wood_floor_deck old_wood_floor wood_table_001 fabric_pattern_07 velour_velvet crepe_satin hessian_230 rough_linen fabric_pattern_05 floral_jacquard quatrefoil_jacquard_fabric dirty_carpet sparse_grass grass_path_2 fabric_leather_02 weathered_planks white_planks_clean dirt_floor brown_mud_dry stone_wall_04 castle_brick_07 old_stone_wall wood_peeling_paint_weathered roof_slates_02 stone_floor dark_paneled_wood red_brick_03".split()
SKIES = "lakeside_sunrise lake_pier the_sky_is_on_fire qwantani_dusk_2_puresky rogland_moonlit_night".split()


def get(url, attempts=14):
    for attempt in range(attempts):
        try:
            with urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=120) as response:
                return response.read()
        except Exception as error:
            last = error
            time.sleep(min(8, 1.5 + attempt))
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
