"""The Prizer Shell Collection: the drive, the museum, the parlor upstairs, the workshop, the passage in the walls,
the round room of skulls, and the dock at Pine Grove afterwards.

blender -b --python tools/blender/room_finale.py -- preview | draft | pano | phones | papers [names...]
Every set is built around its own origin, with north (+Y) ahead of the usual way in.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
import phones
import room_inn as inn
import room_tent as tent
import shells
from kit import box, cylinder, light, place, plain, text
from mathutils import Matrix, Vector
from room_tent import conifer, drape, finish_lights, lathe, mesh_object, picture, tube
from shells import shell, skull

SETS = {"drive": {"drive": (0, -7.0, 1.58)}, "museum": {"museum": (0, 2.6, 1.55)}, "workshop": {"workshop": (0, 2.2, 1.55)}, "parlor": {"parlor": (0, .75, 1.55), "chair": (.42, 4.05, 1.42)},
        "walls": {"walls": (0, 0, 1.55)}, "skulls": {"skulls": (0, 0, 1.55)}, "daylight": {"skulls2": (0, 0, 1.55)}, "dock": {"dock": (0, 0, 1.58)}}
pick = random.Random(69)


def woods():
    return kit.haven_material("wood_table_001", (.50, .29, .17), 1.0)


def brass():
    return plain("Brass", (.72, .48, .18), .26, 1)


def glass():
    return plain("CaseGlass", (.94, .98, .97), .02, transmission=1.0)


@phones.moved
def vitrine(w=1.3, h=2.05, d=.42, shelves=3, back=None):
    """A lighted oak and glass cabinet facing -Y, with its back on y = 0."""
    oak, pane = woods(), glass()
    back = back or kit.haven_material("velour_velvet", (.05, .13, .17), 1.0)
    box("CaseBase", (-w / 2 - .03, -d - .03, 0), (w / 2 + .03, 0, .42), oak, 1.2, "x")
    for i in range(2):
        x0 = -w / 2 + .05 + i * (w / 2)
        box("CasePanel", (x0, -d - .045, .10), (x0 + w / 2 - .10, -d - .025, .34), oak, 1.2, "x", .012)
    box("CaseTop", (-w / 2 - .05, -d - .05, h - .10), (w / 2 + .05, 0, h), oak, 1.2, "x", .012)
    box("CaseBack", (-w / 2, -.02, .42), (w / 2, 0, h - .1), back, 1.0, "z", 0)
    for x in (-w / 2, w / 2 - .035):
        for y in (-d, -.045):
            box("CasePost", (x, y, .42), (x + .035, y + .035, h - .1), oak, 1.2, "z")
    box("CaseMullion", (-.012, -d, .42), (.012, -d + .025, h - .1), oak, 1.2, "z")
    box("CaseGlassFront", (-w / 2 + .035, -d + .010, .42), (w / 2 - .035, -d + .014, h - .1), pane, 1, bevel=0)
    for x in (-w / 2 + .012, w / 2 - .016):
        box("CaseGlassSide", (x, -d + .035, .42), (x + .004, -.045, h - .1), pane, 1, bevel=0)
    levels = [.425] + [.42 + (h - .52) * (i + 1) / shelves for i in range(shelves - 1)]
    for z in levels[1:]:
        box("CaseShelf", (-w / 2 + .035, -d + .03, z - .012), (w / 2 - .035, -.02, z), oak, 1.2, "x", .002)
    for z in levels:
        glow = light("CaseGlow", "AREA", (0, -d * .55, z + (h - .52) / shelves - .03), 11.0 * w, (1, .86, .66), .5, target=(0, -d * .45, z))
        glow.data.shape, glow.data.size, glow.data.size_y = "RECTANGLE", w * .85, .06


@phones.moved
def recorder():
    """A two-reel tape recorder lying on its back."""
    case, steel, dark, tape = plain("RecorderCase", (.12, .15, .14), .5), plain("RecorderSteel", (.62, .60, .56), .24, 1), plain("RecorderBlack", (.012, .012, .012), .35), plain("TapeBrown", (.10, .045, .022), .3)
    box("Recorder", (-.19, -.15, 0), (.19, .15, .11), case, 1, bevel=.012)
    box("RecorderPlate", (-.18, -.14, .108), (.18, .14, .114), steel, 1, bevel=.002)
    for x, r in ((-.09, .062), (.09, .042)):
        lathe("Reel", (x, .035), [(.012, .118), (.078, .118), (.078, .120), (.012, .120)], plain("ReelClear", (.55, .60, .58), .15), 48)
        lathe("ReelTape", (x, .035), [(.024, .121), (r, .121), (r, .128), (.024, .128), (.024, .121)], tape, 48)
        for i in range(3):
            a = i * math.tau / 3 + x * 9
            spoke = box("Spoke", (.010, -.006, .128), (.078, .006, .1305), steel, 1, bevel=0)
            spoke.location, spoke.rotation_euler.z = (x, .035, 0), a
        cylinder("Hub", (x, .035, .127), .016, .02, dark, segments=24)
    box("Heads", (-.035, -.075, .114), (.035, -.045, .138), dark, 1, bevel=.004)
    for i in range(5):
        box("Key", (-.085 + i * .036, -.125, .114), (-.057 + i * .036, -.095, .126), plain("KeyRed", (.45, .03, .02), .4) if i == 4 else plain("KeyCream", (.74, .70, .58), .4), 1, bevel=.003)
    for x in (.12, .155):
        cylinder("Knob", (x, -.11, .122), .012, .018, dark, segments=24)


@phones.moved
def valentine(pattern=0, size=1.0):
    """A sailor's valentine: small shells set in an eight-sided box, hung on a wall. Its back is on y = 0 and it faces +Y."""
    oak, before = woods(), set(bpy.data.objects)
    ring = [(.30 * math.cos(math.radians(22.5 + 45 * i)), .30 * math.sin(math.radians(22.5 + 45 * i))) for i in range(8)]
    for i in range(8):
        (x0, z0), (x1, z1) = ring[i], ring[(i + 1) % 8]
        side = box("ValentineSide", (-math.hypot(x1 - x0, z1 - z0) / 2 - .008, 0, -.014), (math.hypot(x1 - x0, z1 - z0) / 2 + .008, .06, .014), oak, 1.2, "x", .004)
        side.location, side.rotation_euler.y = ((x0 + x1) / 2, 0, (z0 + z1) / 2), -math.atan2(z1 - z0, x1 - x0)
    mesh_object("ValentineBack", [(x, .008, z) for x, z in ring], [tuple(range(8))[::-1]], kit.haven_material("velour_velvet", (.10, .16, .24), 1.0), False, ring)
    for r, count, kind, across in ((0, 1, "scallop", .11), (.085, 8, "cowrie", .040), (.135, 12, ("moon", "cowrie", "scallop", "whelk")[pattern], .058), (.19, 20, "cowrie", .038), (.238, 16, ("scallop", "moon", "whelk", "scallop")[pattern], .055)):
        for i in range(count):
            a = math.tau * i / count
            piece = shell(kind, (r * math.sin(a), .030, r * math.cos(a)), across, seed=59 if kind == "cowrie" else 31 + pattern)
            piece.matrix_world = Matrix.Translation((r * math.sin(a), .026, r * math.cos(a))) @ Matrix.Rotation(a, 4, "Y") @ Matrix.Rotation(math.pi, 4, "Z") @ (Matrix.Rotation(math.pi / 2, 4, "X") if kind in ("cowrie", "moon", "whelk") else Matrix()) @ Matrix.Scale(across, 4)
    bpy.context.view_layer.update()
    for obj in set(bpy.data.objects) - before:
        obj.matrix_world = Matrix.Scale(size, 4) @ obj.matrix_world


def cup(x, y, z, full=True, china=None):
    china = china or plain("China", (.86, .84, .78), .12)
    lathe("Saucer", (x, y), [(.0, z + .004), (.045, z + .005), (.072, z + .014), (.073, z + .017), (.045, z + .009), (.0, z + .008)], china, 40)
    lathe("Cup", (x, y), [(.0, z + .012), (.022, z + .012), (.026, z + .018), (.040, z + .045), (.044, z + .068), (.042, z + .068), (.037, z + .045), (.022, z + .020), (.0, z + .019)], china, 40)
    tube("Handle", [(x + .040, y, z + .056), (x + .062, y, z + .058), (x + .062, y, z + .036), (x + .036, y, z + .032)], .0035, china, 4)
    if full:
        cylinder("Tea", (x, y, z + .056), .0385, .001, plain("Tea", (.20, .075, .02), .08), segments=32)


def books(x0, x1, y, z, turn=0):
    x = x0
    while x < x1:
        w, h = pick.uniform(.022, .045), pick.uniform(.18, .26)
        colour = pick.choice(((.20, .04, .03), (.05, .10, .13), (.16, .12, .05), (.06, .10, .05), (.22, .16, .10)))
        box("Book", (x, y - .08, z), (x + w - .002, y + .07, z + h), plain(f"Book{colour}", colour, .55), 1, bevel=.003)
        x += w


def room(w0, w1, d0, d1, h, paper, openings, trim, floor, ceiling, tile=1.1, grain="z"):
    """Four walls, a floor and a ceiling. openings maps n/s/e/w to spans."""
    box("Floor", (w0, d0, -.06), (w1, d1, 0), floor, 1.9, "y", 0)
    box("Ceiling", (w0, d0, h), (w1, d1, h + .05), ceiling, 2, "x", 0)
    kit.wall("WallS", "y", d0 - .06, (w0, w1), h, .12, paper, openings.get("s", ()), tile, grain)
    kit.wall("WallN", "y", d1 + .06, (w0, w1), h, .12, paper, openings.get("n", ()), tile, grain)
    kit.wall("WallW", "x", w0 - .06, (d0, d1), h, .12, paper, openings.get("w", ()), tile, grain)
    kit.wall("WallE", "x", w1 + .06, (d0, d1), h, .12, paper, openings.get("e", ()), tile, grain)
    if trim:
        def gaps(a, b, spans):
            cuts, at = [], a
            for s in sorted(spans):
                if s[2] < .2:
                    cuts.append((at, s[0] - .08))
                    at = s[1] + .08
            return cuts + [(at, b)]
        for a, b in gaps(w0, w1, openings.get("s", ())):
            box("Skirt", (a, d0, 0), (b, d0 + .025, .15), trim, 1.4, "x")
        for a, b in gaps(w0, w1, openings.get("n", ())):
            box("Skirt", (a, d1 - .025, 0), (b, d1, .15), trim, 1.4, "x")
        for a, b in gaps(d0, d1, openings.get("w", ())):
            box("Skirt", (w0, a, 0), (w0 + .025, b, .15), trim, 1.4, "y")
        for a, b in gaps(d0, d1, openings.get("e", ())):
            box("Skirt", (w1 - .025, a, 0), (w1, b, .15), trim, 1.4, "y")
        for lo, hi in (((w0, d0, h - .10), (w1, d0 + .06, h)), ((w0, d1 - .06, h - .10), (w1, d1, h)), ((w0, d0, h - .10), (w0 + .06, d1, h)), ((w1 - .06, d0, h - .10), (w1, d1, h))):
            box("Cornice", lo, hi, trim, 1.4, bevel=.012)


def door(x0, x1, y, h, material, trim, side=-1, frame=True):
    """A panelled door filling an opening in a wall along X, seen from the side it faces."""
    s = side
    box("Door", (x0, min(y, y + s * .04), .01), (x1, max(y, y + s * .04), h - .02), material, 1.3, "z")
    w = (x1 - x0)
    for z0, z1 in ((.18, .86), (1.02, h - .20)):
        for i in range(2):
            a = x0 + .09 + i * (w - .08) / 2
            box("DoorPanel", (a, min(y + s * .035, y + s * .058), z0), (a + (w - .28) / 2, max(y + s * .035, y + s * .058), z1), material, 1.2, "z", .012)
    if frame:
        for a, b in (((x0 - .10, h), (x0, 0)), ((x1, h), (x1 + .10, 0))):
            box("DoorTrim", (a[0], min(y, y + s * .07), 0), (b[0], max(y, y + s * .07), h + .02), trim, 1.2, "z")
        box("DoorTrim", (x0 - .13, min(y, y + s * .08), h), (x1 + .13, max(y, y + s * .08), h + .13), trim, 1.2, "x")
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.030, location=(x1 - .08, y + s * .10, 1.0))
    bpy.context.active_object.data.materials.append(brass())


def morning(strength=.5, turn=100):
    kit.sky("lakeside_sunrise", strength, turn, (1.0, .96, .92))


# ---------------------------------------------------------------------- THE DRIVE


def roses(x, y, z0, z1, wide, seed):
    """Climbing roses: canes, leaves and round heads."""
    rng = random.Random(seed)
    leaf, cane = plain("RoseLeaf", (.030, .085, .022), .6), plain("RoseCane", (.05, .07, .03), .8)
    petals = [plain(f"Rose{i}", c, .55) for i, c in enumerate(((.62, .10, .12), (.74, .22, .22), (.55, .05, .08)))]
    for i in range(5):
        a = x + rng.uniform(-wide, wide) * .3
        tube("Cane", [(a, y - .05, 0), (a + rng.uniform(-.1, .1), y - .10, (z0 + z1) / 2), (x + rng.uniform(-wide, wide), y - .08, z1)], .009, cane, 3)
    verts, faces = [], []
    for _ in range(int(900 * wide * (z1 - z0))):
        p = Vector((x + rng.gauss(0, wide * .55), y - rng.uniform(.02, .26), rng.uniform(z0, z1)))
        turn = Matrix.Rotation(rng.uniform(0, 6), 3, "Z") @ Matrix.Rotation(rng.uniform(-1.2, 1.2), 3, "X")
        s, n = rng.uniform(.025, .05), len(verts)
        verts += [tuple(p + turn @ Vector(v)) for v in ((0, -s, 0), (s * .6, 0, .006), (0, s, 0), (-s * .6, 0, .006))]
        faces.append((n, n + 1, n + 2, n + 3))
    mesh_object("RoseLeaves", verts, faces, leaf, False)
    head = lathe("RoseHead", (0, 0), [(.0, 0), (.022, .004), (.040, .022), (.038, .042), (.030, .036), (.028, .048), (.018, .040), (.014, .050), (.0, .046)], petals[0], 14)
    head.location.z = -50
    for i in range(int(34 * wide * (z1 - z0))):
        clone = bpy.data.objects.new("Rose", head.data.copy() if i < 3 else heads[i % 3])
        if i < 3:
            heads = (heads if i else []) + [clone.data]
            clone.data.materials[0] = petals[i]
        clone.location = (x + rng.gauss(0, wide * .5), y - rng.uniform(.16, .30), rng.uniform(z0 + .1, z1))
        clone.rotation_euler = (rng.uniform(.8, 1.8), rng.uniform(-.4, .4), rng.uniform(-.6, .6))
        clone.scale = [rng.uniform(.8, 1.35)] * 3
        edges = clone.modifiers.new("Edges", "EDGE_SPLIT")
        edges.split_angle = math.radians(38)
        bpy.context.collection.objects.link(clone)


def range_top(x, peak):
    """The height of the far hills, with one mountain among them."""
    rough = 2.2 * math.sin(x * 2.9 + 1) + 1.1 * math.sin(x * 6.7) + .7 * math.sin(x * 12.1 + 2)
    return max(3, 10 + 4 * math.sin(x * .9) + 24 * max(0, 1 - abs(x - peak) / 4.6) ** 1.35 + 10 * max(0, 1 - abs(x - peak + 5.5) / 3.4) ** 1.2 + rough * .55)


def drive():
    clap = kit.haven_material("white_planks_clean", (.92, .90, .86), 1.15)
    trim, shingle = plain("TrimWhite", (.78, .77, .73), .5), kit.haven_material("roof_slates_02", (.42, .44, .48), 1.0)
    blue, grass = kit.haven_material("wood_peeling_paint_weathered", (.20, .34, .50), 1.0), kit.haven_material("sparse_grass", (.62, 1.0, .40), 2.0)
    gravel, dark = kit.haven_material("grass_path_2", (.95, .90, .82), 1.1), plain("RoomDark", (.012, .012, .014), .5)
    X = 6.25
    mesh_object("Lawn", [(-60, -40, 0), (60, -40, 0), (60, 30, 0), (-60, 30, 0)], [(0, 1, 2, 3)], grass, False, [(0, 0), (48, 0), (48, 28), (0, 28)])
    mesh_object("Path", [(-.8, -40, .012), (.8, -40, .012), (.8, -1.2, .012), (-.8, -1.2, .012)], [(0, 1, 2, 3)], gravel, False, [(0, 0), (1, 0), (1, 24), (0, 24)])
    # The front of the house: a door between two pairs of windows, and one window above it with somebody in it
    windows = [(-4.9, -3.7), (-2.9, -1.7), (1.7, 2.9), (3.7, 4.9)]
    kit.wall("Front", "y", .08, (-X, X), 3.0, .16, clap, tuple((a, b, .85, 2.35) for a, b in windows) + ((-.55, .55, .3, 2.5),), 1.7, "x")
    for o in [o for o in bpy.data.objects if o.name.startswith("Front")]:
        pass
    uppers = [(-4.9, -3.7), (-.75, .75), (3.7, 4.9)]
    before = set(bpy.data.objects)
    kit.wall("Upper", "y", .08, (-X, X), 2.9, .16, clap, tuple((a, b, .65, 2.15) for a, b in uppers), 1.7, "x")
    for o in set(bpy.data.objects) - before:
        o.location.z += 3.0
    box("Sides", (-X, .16, 0), (-X + .2, 9, 5.9), clap, 1.7, "y", 0)
    box("Sides", (X - .2, .16, 0), (X, 9, 5.9), clap, 1.7, "y", 0)
    box("InsideDark", (-X + .3, 1.6, 0), (X - .3, 1.7, 5.9), dark, 1, bevel=0)
    mesh_object("Roof", [(-X - .5, -.6, 5.75), (X + .5, -.6, 5.75), (X + .5, 4.6, 9.4), (-X - .5, 4.6, 9.4)], [(0, 1, 2, 3)], shingle, False, [(0, 0), (7, 0), (7, 3.4), (0, 3.4)], .08)
    box("Eave", (-X - .5, -.62, 5.68), (X + .5, -.5, 5.86), trim, 1.4, "x")
    box("Belt", (-X, -.03, 2.96), (X, .02, 3.10), trim, 1.4, "x")
    for x in (-X, X - .16):
        box("Corner", (x, -.03, 0), (x + .16, .02, 5.75), trim, 1.4, "z")
    lace = kit.haven_material("rough_linen", (1.0, .84, .64), 1.35)
    for (a, b), z in [(w, 0) for w in windows] + [(w, 3.0 - .2) for w in uppers]:
        s, t = z + .85, z + 2.35
        kit.window("Win", "y", .04, a, b, s, t, trim, 2, 2)
        if (a, b) != (-.75, .75):  # nothing between us and her but lace
            box("Pane", (a + .05, .07, s + .05), (b - .05, .075, t - .05), glass(), 1, bevel=0)
        if (a, b) != (-.75, .75):
            drape("Lace", (a + .05, .22), (a + .50, .22), t - .04, lace, folds=9, depth=.025, bottom=s)
            drape("Lace", (b - .50, .22), (b - .05, .22), t - .04, lace, folds=9, depth=.025, bottom=s)
        for side in (-1, 1):
            x0 = a - .52 if side < 0 else b + .10
            box("Shutter", (x0, -.035, s - .02), (x0 + .42, 0, t + .02), blue, 1.3, "z")
            for k in range(14):
                slat = box("Slat", (-.17, -.010, -.028), (.17, .008, .028), blue, 1.3, "x", .002)
                slat.location, slat.rotation_euler.x = (x0 + .21, -.042, s + .08 + k * .103), math.radians(28)
    # Her: a seated shape behind lace, lit from the room
    seated_lady((0, .85, 3.42), 118, 1.05)
    drape("LaceMid", (-.72, .24), (-.36, .24), 5.12, lace, folds=9, depth=.02, bottom=3.65)
    drape("LaceMid", (.36, .24), (.72, .24), 5.12, lace, folds=9, depth=.02, bottom=3.65)
    light("RoomBehind", "AREA", (.5, .3, 5.0), 60, (1, .80, .55), .6, target=(0, .6, 4.2))
    # Steps, door and sign
    for i in range(2):
        box("Step", (-.95, -1.05 + i * .36, i * .15), (.95, -.0, (i + 1) * .15), kit.haven_material("stone_floor", (.86, .84, .80), 1.0), 1.4, "x")
    door(-.52, .52, .06, 2.46, blue, trim)
    box("DoorFill", (-.55, .02, .28), (.55, .10, .5), trim, 1)
    mesh_object("Hood", [(-.95, -.75, 2.72), (.95, -.75, 2.72), (.95, 0, 3.12), (-.95, 0, 3.12)], [(0, 1, 2, 3)], shingle, False, [(0, 0), (1.2, 0), (1.2, .5), (0, .5)], .05)
    for x in (-.85, .85):
        tube("Bracket", [(x, -.02, 2.35), (x, -.35, 2.5), (x, -.62, 2.70)], .025, trim, 4)
    box("SignPost", (1.62, -3.32, 0), (1.72, -3.22, 1.75), trim, 1.2, "z")
    box("SignPost", (3.02, -3.32, 0), (3.12, -3.22, 1.75), trim, 1.2, "z")
    box("SignBoard", (1.60, -3.30, 1.02), (3.14, -3.25, 1.68), trim, 1.2, "x")
    picture("Sign", "f_sign", (2.37, -3.306, 1.35), 1.50, .62)
    roses(-1.25, 0, .2, 2.7, .34, 3)
    roses(1.25, 0, .2, 2.7, .34, 4)
    for x in (-5.4, -3.3, 3.3, 5.4):
        roses(x, -.15, .1, .75, .75, int(x * 10))
    # A white fence behind the visitors, with the lake beyond it
    for i in range(110):
        x = -11 + i * .2
        if abs(x) > .95:
            box("Picket", (x, -10.6, .08), (x + .09, -10.57, 1.0), trim, 1.2, "z", .006)
    for z in (.28, .78):
        box("Rail", (-11, -10.57, z), (-.95, -10.52, z + .08), trim, 1.2, "x")
        box("Rail", (.95, -10.57, z), (11, -10.52, z + .08), trim, 1.2, "x")
    for side in (-1, 1):
        for y in range(11):
            x = side * 11
            for k in range(5):
                box("Picket", (x, -10.5 + y * 1.0 + k * .2, .08), (x + .03, -10.41 + y + k * .2, 1.0), trim, 1.2, "z", .006)
    mesh_object("Lake", [(-260, -300, -1.2), (260, -300, -1.2), (260, -15, -1.2), (-260, -15, -1.2)], [(0, 1, 2, 3)], plain("LakeMorning", (.05, .075, .095), .07), False)
    trees = [conifer(f"DriveTree{i}", h, i + 80) for i, h in enumerate((8, 11, 14))]
    spots = [(pick.uniform(-46, 46), pick.uniform(11, 34)) for _ in range(90)] + [(s * pick.uniform(14, 44), pick.uniform(-13, 12)) for _ in range(46) for s in (-1, 1)]
    far = [(pick.uniform(-250, 250), -302 - pick.uniform(0, 50)) for _ in range(900)]
    for x, y in spots + far:
        clone = bpy.data.objects.new("Fir", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z = (x, y, -.2 if y > -20 else -2.6 + (-302 - y) * .25), pick.uniform(0, 6)
        clone.scale = [pick.uniform(.75, 1.2)] * 3
        bpy.context.collection.objects.link(clone)
    for tree in trees:
        tree.location.z = -90
    hill = [(x * 6.5 - 260, -345 - 40 * k, -4 + k * range_top(x / 4, 13)) for k in range(4) for x in range(81)]
    mesh_object("Hills", hill, [(k * 81 + i, k * 81 + i + 1, k * 81 + i + 82, k * 81 + i + 81) for k in range(3) for i in range(80)], plain("HillBlue", (.10, .14, .17), 1), True)
    morning(.72, 100)
    light("Sun", "SUN", (0, 0, 40), 2.6, (1, .80, .58), .02, target=(13, 26, 26))


# ---------------------------------------------------------------------- THE LADY


def wig():
    """A real set of hair from the cast wardrobe, gone grey, on the milliner's block."""
    folder = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Cast", "tarantella")
    known = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(folder, "tarantella.fbx"), use_anim=False)
    fresh = [o for o in bpy.data.objects if o not in known]
    hair = next(o for o in fresh if o.type == "MESH" and "updo" in o.name.lower())
    if hair.data.shape_keys:
        hair.shape_key_clear()
    hair.data.transform(hair.matrix_world)
    hair.parent = None
    hair.modifiers.clear()
    hair.matrix_world.identity()
    for obj in fresh:
        if obj != hair:
            bpy.data.objects.remove(obj)
    points = [v.co.copy() for v in hair.data.vertices]
    low, high = [[pick(p[a] for p in points) for a in range(3)] for pick in (min, max)]
    size = .235 / (high[0] - low[0])
    print("WIG", low, high, size)
    for v in hair.data.vertices:
        v.co = ((v.co.x - (low[0] + high[0]) / 2) * size, (v.co.y - (low[1] + high[1]) / 2) * size + .022, (v.co.z - high[2]) * size + 1.405)
    material = bpy.data.materials.new("GreyHair")
    material.use_nodes = True
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    image, grey, tone = nodes.new("ShaderNodeTexImage"), nodes.new("ShaderNodeRGBToBW"), nodes.new("ShaderNodeValToRGB")
    image.image = bpy.data.images.load(os.path.join(folder, "elvs_50s_updo_albedo.png"))
    tone.color_ramp.elements[0].color, tone.color_ramp.elements[1].color = (.05, .045, .042, 1), (.62, .58, .54, 1)
    tone.color_ramp.elements[1].position = .30
    links.new(image.outputs["Color"], grey.inputs[0])
    links.new(grey.outputs[0], tone.inputs[0])
    links.new(tone.outputs["Color"], shader.inputs["Base Color"])
    links.new(image.outputs["Alpha"], shader.inputs["Alpha"])
    shader.inputs["Roughness"].default_value = .42
    hair.data.materials.clear()
    hair.data.materials.append(material)
    hair.name = "Wig"
    return hair


def seated_lady(location, turn=0.0, scale=1.0):
    """A linen dress form in a chair, with a wig on a milliner's block. It faces -Y before turning."""
    before = set(bpy.data.objects)
    linen, wood = kit.haven_material("rough_linen", (1.0, .74, .48), 1.2), woods()
    rows = [(.44, .150, .115, 0), (.52, .172, .128, 0), (.62, .142, .105, 0), (.70, .128, .095, 0), (.80, .150, .112, -.005), (.88, .172, .130, -.015), (.95, .182, .118, -.008), (1.01, .176, .095, .0), (1.05, .120, .070, .006), (1.08, .062, .056, .008), (1.13, .050, .050, .006), (1.17, .050, .050, .004)]
    phones.loft("FormBody", rows, linen, 56, 2.3)
    phones.loft("FormHead", [(1.115, .030, .034, -.004), (1.14, .052, .062, -.006), (1.18, .068, .080, -.006), (1.23, .076, .090, -.002), (1.28, .074, .090, .002), (1.32, .058, .072, .004), (1.345, .030, .038, .004), (1.352, .004, .004, .004)], linen, 48, 2.05)
    for name in ("FormBody", "FormHead"):
        obj = [o for o in bpy.data.objects if o.name.startswith(name)][-1]
        layer = obj.data.uv_layers.active or obj.data.uv_layers.new(name="UVMap")
        for loop in obj.data.loops:
            co = obj.data.vertices[loop.vertex_index].co
            layer.data[loop.index].uv = ((co.x + co.y) * 3.0, co.z * 3.0)
    thread = plain("Thread", (.42, .33, .22), .9)
    for x in (-.07, 0, .07):
        tube("Seam", [(x * w * 6.6, -d - .001 + y + abs(x) * .16, z) for z, w, d, y in rows[1:9]], .0012, thread, 2)
    # Grey hair, swept up and pinned
    pins = brass()
    wig()
    for x in (-.03, .035):
        cylinder("Pin", (x, .055, 1.37), .0016, .15, pins, "x", 8)
    # A shawl round the shoulders, open at the front, and a rug over the lap
    wool = kit.haven_material("rough_linen", (.52, .30, .42), .9)
    verts, uvs, faces, n, m = [], [], [], 64, 22
    for j in range(m + 1):
        t = j / m
        z = 1.075 - .50 * t
        for i in range(n + 1):
            a = math.radians(-64 + 308 * i / n)
            fold = 1 + (.05 + .06 * t) * math.sin(a * 11 + 2 * math.sin(t * 3))
            flare = .085 + .14 * min(1, t * 3.2) ** .7 + .03 * t
            dip = .05 * (1 - math.sin(a)) * t
            verts.append((flare * 1.22 * fold * math.cos(a), .006 + flare * .92 * fold * math.sin(a), z - dip))
            uvs.append((i / n * 1.6, t * .9))
    faces = [(j * (n + 1) + i, j * (n + 1) + i + 1, (j + 1) * (n + 1) + i + 1, (j + 1) * (n + 1) + i) for j in range(m) for i in range(n)]
    mesh_object("Shawl", verts, faces, wool, True, uvs, .006)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.013, location=(0, -.128, .955))
    bpy.context.active_object.data.materials.append(pins)
    plaid = kit.haven_material("fabric_pattern_07", (.40, .24, .22), 1.0)
    verts, uvs = [], []
    path = [(.14, .56), (.02, .575), (-.12, .58), (-.26, .57), (-.38, .545), (-.45, .48), (-.47, .38), (-.475, .25), (-.48, .12), (-.49, .03)]
    for j, (y, z) in enumerate(path):
        for i in range(41):
            x = (i / 40 - .5) * (.60 + .06 * j / 9)
            verts.append((x, y - .012 * math.sin(i * .9) * (j > 4), z - .05 * abs(x * 3.2) ** 3 + .012 * math.cos(i * .45) * (j < 6)))
            uvs.append((i / 40 * .9, j * .14))
    mesh_object("LapRug", verts, [(j * 41 + i, j * 41 + i + 1, (j + 1) * 41 + i + 1, (j + 1) * 41 + i) for j in range(9) for i in range(40)], plaid, True, uvs, .008)
    del wood
    place("ArmChair_01", (0, .02, 0), 0, 1.0)
    bpy.context.view_layer.update()
    matrix = Matrix.Translation(location) @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Scale(scale, 4)
    for obj in set(bpy.data.objects) - before:
        if obj.parent is None:
            obj.matrix_world = matrix @ obj.matrix_world


# ---------------------------------------------------------------------- THE MUSEUM


def museum():
    paper = kit.haven_material("floral_jacquard", (1.0, 1.0, .92), 2.7)
    oak, white = woods(), kit.haven_material("white_planks_clean", (.84, .82, .76), 1.05)
    boards = kit.haven_material("old_wood_floor", (.96, .78, .60), 1.2)
    W, D, H = 4.0, 6.5, 2.9
    stairs, staff = (-3.45, -2.45, 0, 2.25), (2.25, 3.15, 0, 2.12)
    room(-W, W, 0, D, H, paper, {"s": ((-.55, .55, 0, 2.2), (-3.2, -1.7, .85, 2.35), (1.7, 3.2, .85, 2.35)), "n": (stairs, staff)}, white, boards, white)
    mesh_object("Rug", [(-1.7, 1.0, .012), (1.7, 1.0, .012), (1.7, 4.3, .012), (-1.7, 4.3, .012)], [(0, 1, 2, 3)], kit.haven_material("fabric_pattern_05", (.32, .46, .62), 1.0), False, [(0, 0), (2, 0), (2, 1.9), (0, 1.9)], .012)
    for a, b in ((-3.2, -1.7), (1.7, 3.2)):
        kit.window("MuseumWindow", "y", -.05, a, b, .85, 2.35, white, 3, 2)
        lace = kit.haven_material("rough_linen", (1.0, .84, .64), 1.35)
        drape("Curtain", (a - .16, .24), (a + .30, .24), 2.46, lace, folds=8, depth=.03, bottom=.55)
        drape("Curtain", (b - .30, .24), (b + .16, .24), 2.46, lace, folds=8, depth=.03, bottom=.55)
        tube("Rod", [(a - .24, .24, 2.48), (b + .24, .24, 2.48)], .012, brass(), 4)
        light("WindowGlow", "AREA", ((a + b) / 2, -.35, 1.7), 95, (1, .88, .72), 1.3, target=((a + b) / 2 * .6, 4, .6))
    door(-.55, .55, -.02, 2.2, kit.haven_material("white_planks_clean", (.30, .46, .62), 1.0), white, 1)
    # Stairs going up into the light, north-west
    sx0, sx1 = stairs[:2]
    for i in range(13):
        box("Stair", (sx0, D + .1 + i * .26, i * .19), (sx1, D + .4 + i * .26, (i + 1) * .19), oak, 1.4, "x", .008)
        box("StairCarpet", (sx0 + .18, D + .085 + i * .26, i * .19 + .01), (sx1 - .18, D + .4 + i * .26, (i + 1) * .19 + .008), kit.haven_material("dirty_carpet", (.34, .12, .12), 1.0), 1.0, "x", .004)
    for x in (sx0 - .06, sx1):
        box("StairWall", (x, D + .12, 0), (x + .06, D + 4, 5.2), paper, 1.1, "z", 0)
    box("StairEnd", (sx0, D + 3.6, 2.4), (sx1, D + 3.7, 5.2), paper, 1.1, "z", 0)
    tube("Banister", [(sx1 - .05, D + .1, 1.0), (sx1 - .05, D + 3.4, 3.42)], .024, oak, 4)
    for a, b in ((sx0 - .10, sx0), (sx1, sx1 + .10)):
        box("Arch", (a, D - .05, 0), (b, D, 2.27), white, 1.2, "z")
    box("Arch", (sx0 - .13, D - .06, 2.25), (sx1 + .13, D, 2.38), white, 1.2, "x")
    light("StairGlow", "AREA", ((sx0 + sx1) / 2, D + 2.0, 4.6), 170, (1, .86, .66), .8, target=((sx0 + sx1) / 2, D + .6, .4))
    # The staff door, north-east
    door(staff[0], staff[1], D + .0, staff[3], oak, white)
    picture("StaffOnly", "f_staff", ((staff[0] + staff[1]) / 2, D - .064, 1.60), .36, .12)
    # The desk, where he can see everything
    box("DeskTop", (-.95, 4.72, .76), (.95, 5.46, .80), oak, 1.3, "x", .008)
    box("DeskBody", (-.90, 4.80, 0), (.90, 5.40, .76), kit.haven_material("dark_paneled_wood", (.95, .70, .50), 1.2), 1.3, "z", .004)
    for i in range(3):
        box("DeskPanel", (-.84 + i * .57, 4.785, .10), (-.30 + i * .57, 4.80, .66), oak, 1.2, "z", .010)
    t = .80
    phones.desk_phone((.66, 5.06, t), 0)
    lathe("Bell", (.12, 4.95), [(.0, t + .062), (.012, t + .060), (.040, t + .046), (.052, t + .022), (.056, t + .012), (.052, t + .012), (.038, t + .038), (.0, t + .050)], brass(), 48)
    lathe("BellFoot", (.12, 4.95), [(.0, t + .012), (.064, t + .010), (.068, t), (.0, t)], woods(), 48)
    cylinder("BellButton", (.12, 4.95, t + .070), .008, .018, brass(), segments=20)
    lathe("MintDish", (.34, 4.93), [(.0, t + .003), (.040, t + .004), (.070, t + .026), (.073, t + .026), (.044, t + .0), (.0, t)], plain("DishGlass", (.62, .74, .70), .06), 40)
    for i in range(14):
        a, r = i * 2.4, .010 + .0032 * i
        cylinder("Mint", (.34 + r * math.cos(a), 4.93 + r * math.sin(a), t + .010 + .005 * (i % 3)), .011, .007, plain("Peppermint", (.86, .74, .70), .25), segments=18)
    box("Visitors", (-.62, 4.86, t), (-.20, 5.16, t + .03), plain("BookLeather", (.05, .06, .09), .5), 1, bevel=.004)
    box("VisitorsPage", (-.605, 4.875, t + .028), (-.215, 5.145, t + .034), plain("PageEdge", (.80, .75, .62), .8), 1, bevel=.002)
    cup(-.05, 5.18, t)
    place("desk_lamp_arm_01", (-.72, 5.26, t + .09), 40, .62)
    shell("conch", (.40, 5.27, t + .055), .19, 40, 62, seed=8)
    chair = place("dining_chair_02", (.1, 5.86, 0), 180, 1.0)
    del chair
    ship = place("dutch_ship_medium", (.9, 6.18, 1.72), 90, .021)
    del ship
    box("ShipShelf", (.45, 6.22 - .16, 1.60), (1.45, D, 1.64), oak, 1.2, "x", .006)
    for i, (x, z) in enumerate(((-1.6, 1.75), (-.6, 1.85))):
        place("fancy_picture_frame_01" if i else "hanging_picture_frame_02", (x, D - .03, z), 0, .8, drop=("wire",))
    # West: the tall cabinet with the best shell in the middle, and the cowries
    vitrine((-W + .02, 3.45, 0), 90, w=1.5, h=2.15)
    x = -W + .22
    box("Plinth", (x - .09, 3.33, .92), (x + .09, 3.57, 1.02), kit.haven_material("velour_velvet", (.24, .04, .05), 1.0), 1)
    shell("chank", (x, 3.45, 1.13), .30, 90, 64, seed=11, left=True, chip=True)
    picture("ChankCard", "f_chank", (x + .12, 3.45, .975), .165, .077, 90)
    kinds = ("conch", "whelk", "moon", "auger", "scallop", "whelk")
    for z in (.43, .92, 1.50):
        for k in range(6):
            y = 2.84 + k * .245
            if z == .92 and 1 < k < 4:
                continue
            kind = kinds[(k + int(z * 10)) % 6]
            size = pick.uniform(.15, .20)
            lying = kind not in ("auger", "scallop")
            shell(kind, (x + pick.uniform(-.05, .05), y, z + size * (.34 if lying else .5)), size, 90 + pick.uniform(-30, 30), 64 if lying else 12, 0, seed=20 + k + int(z * 10))
    vitrine((-W + .02, 1.55, 0), 90, w=1.3, h=1.15, shelves=1)
    for i in range(130):
        a, r = pick.uniform(0, 6.3), .36 * pick.random() ** .5
        shell("cowrie", (x + r * math.cos(a) * .42, 1.55 + r * math.sin(a) * 1.3, .445 + .035 * (1 - r / .36) + .012 * (i % 3)), pick.uniform(.030, .040), pick.uniform(0, 360), seed=59)
    picture("CowrieCard", "f_cowries", (x + .14, 1.55, .50), .20, .093, 90)
    place("antique_ceramic_vase_01", (-3.72, 1.45, 1.15), 0, .8)
    # East: the chest of drawers with one pulled out, and the clam
    cx = W - .28
    box("ChestTop", (cx - .28, 2.98, 1.08), (W, 4.22, 1.12), oak, 1.2, "y", .01)
    for x0, y0, x1, y1 in ((cx - .24, 3.02, W, 3.06), (cx - .24, 4.14, W, 4.18), (W - .03, 3.02, W, 4.18)):
        box("ChestSide", (x0, y0, .08), (x1, y1, 1.08), oak, 1.2, "z")
    box("ChestFoot", (cx - .25, 3.0, 0), (W, 4.2, .10), oak, 1.2, "y")
    for i in range(5):
        z0 = .11 + i * .192
        out = .30 if i == 4 else 0
        box("DrawerFront", (cx - .262 - out, 3.065, z0), (cx - .238 - out, 4.135, z0 + .18), oak, 1.2, "y", .005)
        for y in (3.32, 3.88):
            bpy.ops.mesh.primitive_uv_sphere_add(radius=.016, location=(cx - .278 - out, y, z0 + .09))
            bpy.context.active_object.data.materials.append(brass())
    z0 = .11 + 4 * .192
    box("DrawerFloor", (cx - .54, 3.08, z0 + .02), (W - .04, 4.12, z0 + .03), oak, 1.2, "y", 0)
    for y in (3.07, 4.115):
        box("DrawerSide", (cx - .54, y, z0 + .02), (W - .04, y + .014, z0 + .16), oak, 1.2, "x", 0)
    tissue = kit.haven_material("rough_linen", (1.0, .84, .64), 1.35)
    for k in range(4):
        y = 3.22 + k * .245
        verts = [(cx - .53 + .29 * i / 12, y - .11 + .22 * j / 10, z0 + .05 + pick.uniform(0, .028) + .05 * (abs(j / 5 - 1) ** 2 + abs(i / 6 - 1) ** 2) * .5) for i in range(13) for j in range(11)]
        mesh_object("Tissue", verts, [(i * 11 + j, i * 11 + j + 1, (i + 1) * 11 + j + 1, (i + 1) * 11 + j) for i in range(12) for j in range(10)], tissue, True, [(v[0], v[1]) for v in verts])
        kind = ("whelk", "chank", "conch", "moon")[k]
        shell(kind, (cx - .39, y, z0 + .115), .20 if kind == "chank" else .13, 90, 64, seed=11 if kind == "chank" else 70 + k, left=kind == "chank", chip=kind == "chank")
    place("mantel_clock_01", (cx - .02, 3.60, 1.12), -90, 1.2)
    shell("scallop", (cx - .02, 3.18, 1.20), .17, -90, 0, seed=33)
    shell("auger", (cx - .02, 4.02, 1.21), .19, 20, 8, seed=34)
    box("ClamPlinth", (3.05, 1.45, 0), (3.95, 2.35, .42), white, 1.2, "x", .01)
    shell("clam", (3.62, 1.9, .70), .82, -90, 0, 20, seed=77)
    lower = shell("clam", (3.44, 1.9, .60), .82, -90, 0, 78, seed=77)
    del lower
    picture("ClamCard", "f_clam", (3.04, 1.9, .28), .22, .103, -90)
    valentine((W - .01, 3.6, 1.95), 90, pattern=0)
    valentine((W - .01, 1.9, 1.75), 90, pattern=1)
    valentine((-W + .01, 1.55, 1.98), -90, pattern=2)
    valentine((-.15, D - .01, 2.32), 180, pattern=3, size=.7)
    place("potted_plant_01", (3.55, .55, 0), 20, 1.0)
    place("potted_plant_02", (-3.55, .42, 0), 70, 1.0)
    # Light: the morning, and a few lamps left on for company
    lathe("Shade", (0, 3.0), [(.05, H - .42), (.24, H - .52), (.25, H - .54), (.23, H - .54), (.05, H - .44)], plain("ShadeCream", (.80, .70, .50), .5, emission=.9), 48)
    tube("ShadeCord", [(0, 3.0, H), (0, 3.0, H - .42)], .006, plain("Cord", (.05, .04, .03), .7), 3)
    light("Pendant", "POINT", (0, 3.0, H - .62), 120, (1, .80, .56), .10)
    light("MuseumFill", "AREA", (0, 1.8, 2.75), 190, (1, .90, .78), 2.2, target=(0, 3.6, 0))
    light("DeskGlow", "AREA", (-.1, 4.0, 2.6), 80, (1, .84, .62), .6, target=(-.2, 5.2, .8))
    light("ChankGlow", "SPOT", (-2.6, 3.45, 2.6), 60, (1, .86, .64), .05, target=(-3.8, 3.45, 1.1)).data.spot_size = math.radians(26)
    light("DrawerGlow", "SPOT", (2.4, 3.5, 2.6), 70, (1, .86, .64), .05, target=(3.4, 3.5, .95)).data.spot_size = math.radians(44)
    light("StaffGlow", "AREA", (2.6, 4.9, 2.7), 48, (1, .86, .66), .5, target=(2.7, 6.5, 1.3))
    morning(.55)


# ---------------------------------------------------------------------- THE WORKSHOP


def workshop():
    brick, plaster = kit.haven_material("red_brick_03", (.98, .84, .74), 1.15), kit.haven_material("white_planks_clean", (.74, .70, .62), 1.0)
    oak, boards = woods(), kit.haven_material("wood_planks_dirt", (.78, .60, .44), 1.1)
    deal = kit.haven_material("weathered_planks", (.74, .58, .42), 1.1)
    W, D, H = 3.2, 5.4, 2.75
    out = (-2.75, -1.75, 0, 2.15)
    room(-W, W, 0, D, H, brick, {"s": (out, (-.5, .5, 0, 2.12)), "n": ((-1.7, 1.1, 1.35, 2.25),)}, None, boards, plaster, 1.5, "z")
    # The way back to the museum, and the back door standing open on the morning
    door(-.5, .5, -.02, 2.12, oak, plaster, 1)
    for a, b in ((out[0] - .10, out[0]), (out[1], out[1] + .10)):
        box("BackTrim", (a, 0, 0), (b, .05, 2.17), plaster, 1.2, "z")
    box("BackTrim", (out[0] - .13, 0, 2.15), (out[1] + .13, .06, 2.28), plaster, 1.2, "x")
    leaf = box("BackDoor", (0, 0, .01), (.98, .045, 2.12), kit.haven_material("wood_peeling_paint_weathered", (.20, .34, .50), 1.0), 1.3, "z")
    leaf.location, leaf.rotation_euler.z = (out[0], -.10, 0), math.radians(-105)
    mesh_object("Yard", [(-20, -20, -.05), (20, -20, -.05), (20, -.12, -.05), (-20, -.12, -.05)], [(0, 1, 2, 3)], kit.haven_material("sparse_grass", (.62, .80, .46), 1.0), False, [(0, 0), (16, 0), (16, 8), (0, 8)])
    tree = conifer("YardTree", 9, 5)
    for x, y in ((-6, -13), (-3.5, -15), (-1, -14), (-8, -11), (-4.6, -18)):
        clone = bpy.data.objects.new("Fir", tree.data)
        clone.location = (x, y, -.2)
        bpy.context.collection.objects.link(clone)
    tree.location.z = -90
    light("BackMorning", "AREA", (-2.3, -1.2, 1.6), 100, (1, .90, .76), 1.2, target=(-1.4, 2.6, .5))
    kit.window("BenchWindow", "y", D + .06, -1.7, 1.1, 1.35, 2.25, plaster, 4, 2)
    light("BenchDay", "AREA", (-.3, D + .5, 2.0), 60, (.92, .94, 1.0), 1.6, target=(-.3, 3.4, .9))
    # The workbench under the window: molds, plaster, and six shells in a row
    box("BenchTop", (-1.95, 4.62, .84), (1.35, 5.38, .90), deal, 1.4, "x", .01)
    for x in (-1.85, -.35, 1.18):
        box("BenchLeg", (x, 4.68, 0), (x + .10, 4.78, .84), deal, 1.2, "z")
        box("BenchLeg", (x, 5.22, 0), (x + .10, 5.32, .84), deal, 1.2, "z")
    box("BenchShelf", (-1.9, 4.72, .22), (1.3, 5.32, .25), deal, 1.4, "x")
    t = .90
    box("Mat", (-1.10, 4.72, t), (.42, 5.02, t + .008), kit.haven_material("velour_velvet", (.05, .13, .17), 1.0), 1)
    for i, (kind, options) in enumerate((("chank", dict(seed=11, left=True, chip=True)), ("chank", dict(seed=11, left=True, chip=True)), ("conch", dict(seed=23)), ("scallop", dict(seed=31, made=True)), ("whelk", dict(seed=47, made=True)), ("cowrie", dict(seed=59)))):
        x = -.98 + i * .255
        size = .19 if kind != "cowrie" else .13
        if kind == "scallop":
            shell(kind, (x, 4.88, t + .10), .17, 0, 0, -22, **options)
        else:
            shell(kind, (x, 4.87, t + .008 + size * (.32 if kind != "cowrie" else .20)), size, 0, 62 if kind != "cowrie" else 0, **options)
    lamp = place("desk_lamp_arm_01", (.78, 5.05, t + .12), 200, .85)
    del lamp
    light("BenchLamp", "SPOT", (.55, 4.72, t + .62), 34, (1, .80, .50), .04, target=(-.3, 4.88, t)).data.spot_size = math.radians(80)
    place("magnifying_glass_01", (.55, 4.80, t + .012), 30, .8)
    place("vintage_microscope", (-1.62, 5.02, t), 20, .95)
    place("chemistry_set", (-.55, 5.24, t + .01), 0, .72)
    for i, (x, r) in enumerate(((1.12, .055), (1.18, .045), (1.05, .05))):
        lathe("GluePot", (x, 5.22 - i * .15), [(.0, t), (r, t), (r * 1.05, t + .10), (r * .85, t + .12), (r * .8, t + .12), (r * .9, t + .02), (.0, t + .02)], plain(f"Pot{i}", ((.20, .10, .05), (.05, .10, .12), (.42, .36, .26))[i], .3), 32)
        cylinder("Brush", (x + .02, 5.22 - i * .15, t + .15), .005, .16, oak, segments=8)
    # Plaster shells drying on racks, west
    for x, name in ((-W + .22, "Rack"),):
        for z in (.35, .85, 1.35, 1.85):
            box(name, (-W, 2.35, z - .03), (-W + .42, 4.45, z), deal, 1.4, "y", .004)
        for y in (2.35, 3.38, 4.41):
            box(name, (-W + .36, y, 0), (-W + .42, y + .05, 2.05), deal, 1.2, "z")
    rubber = plain("MoldRubber", (.34, .11, .055), .6)
    for z in (.35, .85):
        for k in range(6):
            y = 2.52 + k * .165 + (.03 if k > 2 else 0)
            half = box("Mold", (-W + .10, y, z), (-W + .36, y + .13, z + .16 + .05 * (k % 2)), rubber, 1, bevel=.022)
            del half
            text(str(k + 1 + int(z > .5) * 6), (-W + .362, y + .065, z + .09), .06, plain("Chalk", (.78, .76, .70), .9), "east")
    for z, row in ((.35, 5), (.85, 5), (1.35, 7), (1.85, 7)):
        for k in range(row):
            y = (3.62 if row == 5 else 3.55) + k * (.17 if row == 5 else .125)
            if row == 7 and k == 6:
                continue
            kind = ("conch", "whelk", "chank", "moon")[(k + int(z * 7)) % 4]
            shell(kind, (-W + .20, y, z + .055), .145, pick.uniform(60, 120), 64, seed=90 + k % 3, plaster=True)
    # Boxes of tape, labelled in blue
    for i, (page, z) in enumerate((("f_reel1", 1.35), ("f_reel2", 1.35), ("f_reel3", 1.35), ("f_reel1", 1.85), ("f_reel2", 1.85))):
        y = 2.44 + (i % 3) * .31
        for j in range(3 if i != 2 else 1):
            box("TapeBox", (-W + .08, y, z + j * .034), (-W + .36, y + .28, z + .032 + j * .034), plain(f"TapeBox{j % 2}", ((.62, .56, .44), (.34, .12, .08))[j % 2], .6), 1, bevel=.002)
        picture("TapeLabel", page, (-W + .362, y + .14, z + (.082 if i != 2 else .016)), .24, .030 if i != 2 else .030, 90)
    # The table with the wage book, east
    box("PayTop", (2.10, 2.55, .74), (W - .02, 3.95, .78), oak, 1.3, "y", .008)
    for x in (2.14, W - .12):
        for y in (2.60, 3.84):
            box("PayLeg", (x, y, 0), (x + .07, y + .07, .74), oak, 1.2, "z")
    picture("Wages", "wages", (2.42, 3.22, .806), .46, .311, -90, True)
    box("WageBook", (2.255, 2.985, .78), (2.585, 3.455, .805), plain("BookLeather", (.05, .06, .09), .5), 1, bevel=.004)
    mint = plain("Peppermint", (.86, .74, .70), .25)
    lathe("MintTin", (2.50, 2.78), [(.0, .78), (.062, .78), (.062, .812), (.058, .812), (.058, .786), (.0, .786)], plain("TinRed", (.36, .03, .03), .3, .5), 40)
    for i in range(9):
        a, r = i * 2.4, .012 + .004 * i
        cylinder("Mint", (2.50 + r * math.cos(a), 2.78 + r * math.sin(a), .792 + .003 * (i % 3)), .011, .007, mint, segments=18)
    place("vintage_oil_lamp", (2.95, 3.72, .78), 0, .5)
    light("PayLamp", "POINT", (2.80, 3.62, 1.16), 20, (1, .72, .42), .05)
    place("wooden_stool_01", (1.75, 3.35, 0), 20, 1.05)
    for i, (z, turn) in enumerate(((0, 6), (.45, -5))):
        place("wooden_crate_02", (2.55, 4.72, z), 90 + turn, .9)
    # The wall that isn't a wall: matchboard with a hairline round it and a shelf of glue
    box("Panel", (W - .035, .55, 0), (W, 2.15, 2.2), kit.haven_material("dark_wooden_planks", (.80, .62, .46), 1.15), 1.4, "z", 0)
    for y in (.90, 1.75):
        box("HairLine", (W - .0365, y, 0), (W - .034, y + .005, 2.02), plain("Void", (.002, .002, .002), 1), 1, bevel=0)
    box("HairLine", (W - .0365, .90, 2.015), (W - .034, 1.755, 2.02), plain("Void", (.002, .002, .002), 1), 1, bevel=0)
    box("GlueShelf", (W - .20, 1.02, 1.32), (W - .035, 1.64, 1.345), oak, 1.2, "y", .003)
    for k in range(4):
        r = .042
        lathe("GlueJar", (W - .11, 1.12 + k * .14), [(.0, 1.345), (r, 1.345), (r, 1.43), (r * .7, 1.445), (r * .7, 1.465), (.0, 1.465)], plain(f"Pot{k % 3}", ((.20, .10, .05), (.05, .10, .12), (.42, .36, .26))[k % 3], .3), 28)
    # Work lights
    for x, y in ((-1.4, 2.7), (1.3, 2.6)):
        lathe("WorkShade", (x, y), [(.03, H - .34), (.17, H - .46), (.175, H - .47), (.16, H - .465), (.03, H - .36)], plain("ShadeGreen", (.02, .10, .06), .35, .3), 40)
        tube("WorkCord", [(x, y, H), (x, y, H - .34)], .005, plain("Cord", (.05, .04, .03), .7), 3)
        light("WorkLamp", "POINT", (x, y, H - .52), 52, (1, .80, .54), .06)
    light("ShopFill", "AREA", (0, 1.4, 2.65), 55, (1, .90, .78), 1.6, target=(0, 3.5, .4))
    light("RackGlow", "AREA", (-1.6, 3.2, 2.6), 42, (1, .84, .60), .6, target=(-3.1, 3.4, 1.2))
    light("PanelGlow", "AREA", (1.6, 1.3, 2.6), 22, (1, .84, .60), .5, target=(3.2, 1.3, 1.1))
    morning(.5)


# ---------------------------------------------------------------------- UPSTAIRS


def parlor():
    paper = kit.haven_material("floral_jacquard", (1.0, .82, .72), 2.9)
    oak, white, boards = woods(), kit.haven_material("white_planks_clean", (.80, .76, .68), 1.0), kit.haven_material("old_wood_floor", (.84, .64, .48), 1.1)
    W, D, H = 2.6, 4.7, 2.75
    room(-W, W, 0, D, H, paper, {"n": ((-.95, .95, .62, 2.25),), "s": ((-.48, .48, 0, 2.1),)}, white, boards, white)
    mesh_object("Rug", [(-1.6, 1.3, .012), (1.6, 1.3, .012), (1.6, 4.1, .012), (-1.6, 4.1, .012)], [(0, 1, 2, 3)], kit.haven_material("fabric_pattern_07", (.62, .30, .28), 1.0), False, [(0, 0), (1.9, 0), (1.9, 1.6), (0, 1.6)], .012)
    kit.window("ParlorWindow", "y", D + .05, -.95, .95, .62, 2.25, white, 2, 2)
    lace, velvet = kit.haven_material("rough_linen", (1.0, .84, .64), 1.35), kit.haven_material("velour_velvet", (.42, .13, .16), 1.1)
    drape("Net", (-.95, D - .05), (.95, D - .05), 2.32, lace, folds=6, depth=.02, bottom=1.45)
    drape("Curtain", (-1.38, D - .12), (-.78, D - .12), 2.42, velvet, folds=5, depth=.05, bottom=.02)
    drape("Curtain", (.78, D - .12), (1.38, D - .12), 2.42, velvet, folds=5, depth=.05, bottom=.02)
    tube("Rod", [(-1.5, D - .12, 2.45), (1.5, D - .12, 2.45)], .016, brass(), 4)
    door(-.48, .48, -.02, 2.1, white, white, 1)
    # Her chair, with its back to the door
    seated_lady((0, 2.80, 0), 180, 1.0)
    # Tea on her left, wool on her right
    place("round_wooden_table_02", (-.95, 2.75, 0), 0, .82)
    tz = .75 * .82
    cylinder("Cloth", (-.95, 2.75, tz + .003), .34, .006, lace, segments=64)
    cup(-1.05, 2.62, tz + .006, False)
    cup(-.84, 2.84, tz + .006, True)
    lathe("Pot", (-1.06, 2.90), [(.0, tz + .01), (.05, tz + .01), (.082, tz + .05), (.078, tz + .10), (.045, tz + .135), (.03, tz + .14), (.012, tz + .15), (.014, tz + .165), (.0, tz + .17)], plain("China", (.86, .84, .78), .12), 48)
    tube("Spout", [(-1.13, 2.86, tz + .06), (-1.17, 2.84, tz + .08), (-1.19, 2.83, tz + .13)], .011, plain("China", (.86, .84, .78), .12), 5)
    place("side_table_01", (.98, 2.70, 0), 0, 1.0)
    recorder((.98, 2.70, .60), 8)
    basket = place("wicker_basket_01", (.98, 2.70, .55), 8, 2.15)
    del basket
    for i, (x, y, z, c) in enumerate(((.74, 2.60, .72, (.46, .10, .12)), (.76, 2.82, .72, (.20, .24, .40)), (1.22, 2.60, .72, (.72, .62, .40)), (1.21, 2.84, .71, (.24, .34, .22)))):
        wool = plain(f"Wool{i}", c, .95)
        for k in range(16):
            a, b = pick.uniform(0, 3.1), pick.uniform(0, 3.1)
            basis = Matrix.Rotation(a, 3, "X") @ Matrix.Rotation(b, 3, "Y")
            tube("Yarn", [tuple(Vector((x, y, z)) + basis @ Vector((.060 * math.cos(q * .79), .060 * math.sin(q * .79), .004 * k % .012))) for q in range(9)], .0055, wool, 2)
    for s in (-1, 1):
        cylinder("Needle", (.98 + s * .10, 2.86, .82), .003, .30, plain("Needle", (.60, .60, .62), .3, 1), segments=8).rotation_euler = (.5, s * .5, 0)
    # The wedding picture over the drawers, west; her writing table, east
    place("vintage_wooden_drawer_01", (-W + .47, 1.75, 0), 90, .82)
    box("Frame", (-W + .005, 1.41, 1.30), (-W + .035, 2.09, 1.84), oak, 1.2, "y", .008)
    picture("Wedding", "f_wedding", (-W + .038, 1.75, 1.57), .60, .464, 90)
    place("brass_candleholders", (-W + .40, 1.35, .895), 20, .8)
    place("antique_ceramic_vase_01", (-W + .42, 2.15, .895), 0, .7)
    place("wooden_table_02", (W - .38, 1.70, 0), 90, .95)
    page = picture("Letter", "letter", (W - .40, 1.70, .7625), .21, .27, -90, True)
    del page
    box("Envelope", (W - .30, 1.42, .761), (W - .19, 1.58, .763), plain("Envelope", (.70, .64, .50), .8), 1, bevel=0)
    shell("cowrie", (W - .30, 1.80, .785), .06, 30, seed=59)
    place("dining_chair_02", (W - .95, 1.72, 0), 100, .95)
    books(W - .32, W - .05, 2.02, .76)
    place("vintage_day_bed", (-1.55, .55, 0), 0, .8)
    place("standing_picture_frame_01", (W - .2, 2.0, .76), -60, .8)
    # Morning through the net, and one small lamp
    light("ParlorSun", "SUN", (0, 0, 40), 2.4, (1, .80, .56), .02, target=(-5, -20, 24))
    light("ParlorWindowGlow", "AREA", (0, D + .5, 1.6), 190, (1, .90, .76), 1.6, target=(0, 1.8, .8))
    light("ParlorFill", "AREA", (0, 1.2, 2.6), 95, (1, .84, .70), 1.6, target=(0, 2.8, .6))
    light("FormFill", "AREA", (.9, 4.2, 2.2), 24, (1, .88, .74), .6, target=(0, 2.7, 1.0))
    light("WeddingGlow", "AREA", (-1.4, 1.7, 2.55), 34, (1, .82, .58), .4, target=(-W, 1.75, 1.5))
    light("LetterGlow", "AREA", (1.7, 1.6, 2.5), 34, (1, .82, .58), .4, target=(W - .4, 1.7, .7))
    morning(.6, 280)


# ---------------------------------------------------------------------- IN THE WALLS


def walls():
    lath, stud = kit.haven_material("weathered_planks", (.60, .47, .35), 1.0), kit.haven_material("dark_wooden_planks", (.72, .54, .40), 1.0)
    boards, void = kit.haven_material("wood_planks_dirt", (.62, .48, .36), 1.0), plain("Void", (.002, .002, .002), 1)
    paint = plain("Limewash", (.60, .56, .48), .92)
    S, N, W, H = -3.2, 4.0, .46, 2.7
    box("Floor", (-1.6, S, -.05), (1.6, N + .2, 0), boards, 1.5, "y", 0)
    box("Roof", (-1.6, S, H), (1.6, N + .2, H + .05), stud, 1.5, "y", 0)
    for side in (-1, 1):
        x = side * W
        for i in range(52):
            z = .02 + i * .052
            box("Lath", (min(x, x + side * .012), S, z), (max(x, x + side * .012), 2.6, z + .040), lath, 1.6, "y", 0)
        box("Plaster", (min(x + side * .014, x + side * .06), S, 0), (max(x + side * .014, x + side * .06), 2.6, H), paint, 1, bevel=0)
        for y in (-2.6, -1.7, -.8, .75, 1.7, 2.5):
            box("Stud", (min(x, x - side * .055), y - .045, 0), (max(x, x - side * .055), y + .045, H), stud, 1.4, "z", .004)
    box("SouthEnd", (-1, S - .05, 0), (1, S, H), stud, 1.5, "z", 0)
    # Peepholes: three on the museum side with slides, each throwing a thin line of light
    for y, power in ((-1.25, 26), (-.05, 34), (1.22, 26)):
        box("PeepPlate", (W - .008, y - .07, 1.46), (W + .002, y + .07, 1.60), oak_plate(), 1, bevel=.002)
        cylinder("Peep", (W - .010, y, 1.53), .011, .004, plain("PeepLight", (1, .84, .58), .3, emission=26), "x", 24)
        beam = light("PeepBeam", "SPOT", (W - .02, y, 1.53), power, (1, .82, .56), .008, target=(-W, y + .05, 1.42))
        beam.data.spot_size, beam.data.spot_blend = math.radians(16), .6
        cushion = phones.moved(phones.loft)((W - .24, y, 0), 0, name="KneeCushion", rings=[(.0, .15, .15, 0), (.02, .19, .19, 0), (.05, .19, .19, 0), (.07, .13, .13, 0)], material=kit.haven_material("velour_velvet", (.30, .08, .10), 1.0), segments=40, power=4.2) if y == -.05 else None
        del cushion
    # What he keeps here: a hook, a clean handkerchief, a flask, slippers
    box("Peg", (-W + .0, -.32, 1.62), (-W + .02, .30, 1.70), stud, 1.2, "y", .003)
    for y in (-.22, 0, .22):
        cylinder("Hook", (-W + .045, y, 1.655), .008, .055, brass(), "x", 12)
    drape("Handkerchief", (-W + .055, -.075), (-W + .055, .075), 1.655, kit.haven_material("rough_linen", (1.0, .84, .64), 1.35), folds=9, depth=.012, bottom=1.42)
    box("Ledge", (-W, .38, .86), (-W + .17, .70, .885), stud, 1.2, "y", .003)
    flask = plain("FlaskPlaid", (.30, .05, .05), .35, .2)
    lathe("Flask", (-W + .085, .48), [(.0, .885), (.040, .885), (.040, 1.08), (.032, 1.10), (.0, 1.10)], flask, 36)
    lathe("FlaskCup", (-W + .085, .48), [(.0, 1.10), (.034, 1.10), (.036, 1.165), (.0, 1.17)], plain("FlaskSteel", (.62, .60, .56), .24, 1), 36)
    lathe("MintTin", (-W + .085, .62), [(.0, .885), (.045, .885), (.045, .912), (.0, .912)], plain("TinRed", (.36, .03, .03), .3, .5), 36)
    for s in (-1, 1):
        slipper = phones.moved(phones.loft)((-W + .17 + s * .055, .56, 0), 4 * s, name="Slipper", rings=[(.0, .042, .125, 0), (.02, .046, .130, 0), (.045, .042, .120, -.005), (.062, .030, .060, -.05), (.066, .008, .02, -.06)], material=kit.haven_material("dirty_carpet", (.16, .20, .30), 1.0), segments=36, power=2.6)
        del slipper
    # North, the passage meets the outside of the round room: doors in a curve, and light under one of them
    radius, cy = 2.4, N + 2.35
    for i in range(-3, 4):
        a = math.radians(-90 + i * 23)
        cx, y = radius * math.cos(a), cy + radius * math.sin(a)
        turn = math.degrees(a) + 90
        lit = i == 0
        leaf = box("RoundDoor", (-.36, -.03, .03), (.36, .03, 2.05), stud, 1.2, "z", .006)
        leaf.location, leaf.rotation_euler.z = (cx, y, 0), math.radians(turn)
        for z in (.35, 1.55):
            strap = box("Strap", (-.34, -.045, z), (.34, -.028, z + .06), plain("OldIron", (.10, .085, .075), .5, .8), 1)
            strap.location, strap.rotation_euler.z = (cx, y, 0), math.radians(turn)
        frame = box("RoundPost", (.36, -.07, 0), (.60, .09, H), kit.haven_material("old_stone_wall", (.62, .56, .50), 1.0), 1.6, "z", .006)
        frame.location, frame.rotation_euler.z = (cx, y, 0), math.radians(turn)
        head = box("RoundHead", (-.60, -.07, 2.05), (.60, .09, H), kit.haven_material("old_stone_wall", (.62, .56, .50), 1.0), 1.6, "x", .006)
        head.location, head.rotation_euler.z = (cx, y, 0), math.radians(turn)
        if lit:
            glow = box("DoorLight", (-.35, -.012, .001), (.35, .02, .03), plain("DoorLight", (1, .80, .46), .3, emission=34), 1, bevel=0)
            glow.location, glow.rotation_euler.z = (cx, y, 0), math.radians(turn)
            spill = light("DoorSpill", "AREA", (cx, y - .10, .05), 34, (1, .78, .44), .6, target=(0, y - 1.6, 0))
            spill.data.shape, spill.data.size, spill.data.size_y = "RECTANGLE", .7, .04
    for x in (-1.6, 1.6):
        box("BendWall", (min(x, x + .05), 2.6, 0), (max(x, x + .05), N + 1.6, H), lath, 1.5, "y", 0)
    for s in (-1, 1):
        box("BendReturn", (min(s * W, s * 1.6), 2.58, 0), (max(s * W, s * 1.6), 2.64, H), lath, 1.5, "x", 0)
    # Eight levers on the left-hand wall, with his card above them
    box("LeverBoard", (-W + .0, 1.00, .92), (-W + .03, 1.62, 1.34), stud, 1.2, "y", .006)
    iron = plain("OldIron", (.10, .085, .075), .5, .8)
    for i in range(8):
        y = 1.05 + i * .074
        box("LeverSlot", (-W + .029, y - .006, .98), (-W + .032, y + .006, 1.28), void, 1, bevel=0)
        tube("Lever", [(-W + .03, y, 1.06), (-W + .10, y, 1.16), (-W + .13, y, 1.22)], .0065, iron, 4)
        bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=.015, location=(-W + .134, y, 1.232))
        bpy.context.active_object.data.materials.append(brass())
    picture("LeverCard", "f_levers", (-W + .012, 1.31, 1.52), .33, .2475, 90)
    light("LeverGlow", "SPOT", (.30, 1.20, 2.3), 95, (1, .80, .54), .04, target=(-W, 1.31, 1.3)).data.spot_size = math.radians(46)
    light("WallFill", "AREA", (0, -.4, 2.6), 130, (.62, .74, 1.0), .6, target=(0, .6, .6))
    light("HookGlow", "SPOT", (.32, .1, 2.4), 60, (1, .80, .54), .04, target=(-W, .1, 1.3)).data.spot_size = math.radians(48)
    light("BendFill", "AREA", (0, 3.6, 2.6), 80, (.62, .74, 1.0), .8, target=(0, 4.2, .6))
    light("SouthFill", "AREA", (0, -2.2, 2.6), 55, (.62, .74, 1.0), .6, target=(0, -2.4, .6))
    kit.sky("rogland_moonlit_night", .004)


def oak_plate():
    return plain("PeepBrass", (.55, .38, .16), .35, 1)


# ---------------------------------------------------------------------- THE ROOM OF SKULLS


def mosaic():
    """Plaster set with thousands of small shells."""
    if "ShellMosaic" in bpy.data.materials:
        return bpy.data.materials["ShellMosaic"]
    material = plain("ShellMosaic", (.6, .5, .4), .45)
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    coords = nodes.new("ShaderNodeTexCoord")
    cells = nodes.new("ShaderNodeTexVoronoi")
    cells.inputs["Scale"].default_value = 21
    links.new(coords.outputs["Object"], cells.inputs["Vector"])
    ramp = nodes.new("ShaderNodeValToRGB")
    for element, colour, at in zip((ramp.color_ramp.elements[0], ramp.color_ramp.elements[1], ramp.color_ramp.elements.new(.35), ramp.color_ramp.elements.new(.7)), ((.70, .58, .42), (.40, .22, .13), (.62, .40, .30), (.74, .68, .58)), (0, 1, .35, .7)):
        element.position, element.color = at, (*colour, 1)
    grey = nodes.new("ShaderNodeRGBToBW")
    links.new(cells.outputs["Color"], grey.inputs[0])
    links.new(grey.outputs[0], ramp.inputs[0])
    edge = nodes.new("ShaderNodeValToRGB")
    edge.color_ramp.elements[0].color, edge.color_ramp.elements[0].position = (1, 1, 1, 1), .35
    edge.color_ramp.elements[1].color, edge.color_ramp.elements[1].position = (.10, .08, .06, 1), .72
    scaled = nodes.new("ShaderNodeMath")
    scaled.operation, scaled.inputs[1].default_value = "MULTIPLY", 1.0
    links.new(cells.outputs["Distance"], scaled.inputs[0])
    links.new(scaled.outputs[0], edge.inputs[0])
    mix = nodes.new("ShaderNodeMix")
    mix.data_type, mix.blend_type = "RGBA", "MULTIPLY"
    mix.inputs[0].default_value = 1
    links.new(ramp.outputs[0], mix.inputs[6])
    links.new(edge.outputs[0], mix.inputs[7])
    links.new(mix.outputs[2], shader.inputs["Base Color"])
    dome = nodes.new("ShaderNodeMath")
    dome.operation, dome.inputs[0].default_value = "SUBTRACT", 1.0
    links.new(cells.outputs["Distance"], dome.inputs[1])
    bump = nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value, bump.inputs["Distance"].default_value = .9, .03
    links.new(dome.outputs[0], bump.inputs["Height"])
    links.new(bump.outputs[0], shader.inputs["Normal"])
    return material


def skulls(open_doors=False):
    stone, tiles = kit.haven_material("old_stone_wall", (.74, .66, .56), 1.0), kit.haven_material("stone_floor", (.62, .56, .50), 1.0)
    oak, iron, set_shells = kit.haven_material("dark_wooden_planks", (.78, .56, .40), 1.1), plain("OldIron", (.10, .085, .075), .5, .8), mosaic()
    leaf_wood = kit.haven_material("dark_wooden_planks", (1.0, .78, .60), 1.5)
    R, H, sides = 2.7, 3.3, 8
    cylinder("RoundFloor", (0, 0, -.05), R + 2.6, .1, tiles, segments=64)
    floor = [o for o in bpy.data.objects if o.name.startswith("RoundFloor")][0]
    layer = floor.data.uv_layers.active
    for loop in floor.data.loops:
        co = floor.data.vertices[loop.vertex_index].co
        layer.data[loop.index].uv = (co.x / 1.6, co.y / 1.6)
    # A compass rose of shells in the floor
    for i in range(16):
        a = math.tau * i / 16
        for k in range(5 if i % 2 else 8):
            r = .55 + k * .13
            shell("cowrie", (r * math.sin(a), r * math.cos(a), .012), .07, 90 - math.degrees(a), seed=59)
    width = 2 * R * math.tan(math.pi / sides)
    for i in range(sides):
        a = math.pi / 2 - i * math.tau / sides
        before = set(bpy.data.objects)
        kit.wall(f"Round{i}", "y", .20, (-width / 2 - .10, width / 2 + .10), H, .40, set_shells, ((-.44, .44, 0, 2.08),), 1.9, "z")
        # The door: planks, straps, and no handle at all
        leaf = [box("SkullDoor", (-.43, 0, .035), (.43, .05, 2.06), leaf_wood, 1.2, "z", .005)]
        for z in (.30, 1.62):
            leaf.append(box("DoorStrap", (-.41, -.014, z), (.41, .004, z + .07), iron, 1))
            leaf += [cylinder("Stud", (x, -.018, z + .035), .011, .012, brass(), "y", 14) for x in (-.36, -.18, 0, .18, .36)]
        for j in range(3):
            leaf.append(box("PlankLine", (-.215 + j * .215, -.002, .04), (-.209 + j * .215, .002, 2.05), plain("Void", (.002, .002, .002), 1), 1, bevel=0))
        if open_doors:
            hinge = Matrix.Translation((-.43, .06, 0)) @ Matrix.Rotation(math.radians(98), 4, "Z") @ Matrix.Translation((.43, 0, 0))
            bpy.context.view_layer.update()
            for part in leaf:
                part.matrix_world = hinge @ part.matrix_world
            box("Beyond", (-1.3, 1.55, 0), (1.3, 1.6, H), kit.haven_material("white_planks_clean", (.92, .86, .74), 1.1), 1.4, "z", 0)
            beam = light("Daylight", "AREA", (0, 1.0, 2.5), 62, (1, .88, .68), .7, target=(0, -.6, .3))
            del beam
        # An arch of real shells round each door
        for s in (-1, 1):
            for k in range(13):
                shell(("moon", "whelk", "cowrie")[k % 3], (s * .515, -.025, .10 + k * .16), .115, 0, 64 if k % 3 != 2 else 0, seed=100 + k % 3)
        for k in range(8):
            shell("scallop", (-.49 + k * .14, -.045, 2.20), .155, 0, 0, seed=31 + k % 2)
        # A ledge of skulls above it, all looking down
        box("Ledge", (-width / 2 + .02, -.24, 2.42), (width / 2 - .02, .02, 2.47), stone, 1.6, "x", .008)
        for k in range(6):
            skull((-.86 + k * .344, -.10, 2.47), pick.uniform(-14, 14), 1.06, 7)
        for k in range(5):
            skull((-.70 + k * .35, -.06, 2.72), pick.uniform(-14, 14), 1.0, 9)
        box("Ledge2", (-width / 2 + .02, -.18, 2.68), (width / 2 - .02, .02, 2.72), stone, 1.6, "x", .008)
        turn = Matrix.Rotation(a - math.pi / 2, 4, "Z") @ Matrix.Translation((0, R, 0))
        bpy.context.view_layer.update()
        for obj in set(bpy.data.objects) - before:
            obj.matrix_world = turn @ obj.matrix_world
        # In the corners, a tall mirror on a brass pivot with a skull over it
        b = a - math.pi / sides
        far = R / math.cos(math.pi / sides) - .30
        before = set(bpy.data.objects)
        silver = plain("Mirror", (.90, .91, .90), .015, 1)
        frame = phones.loft("MirrorFrame", [(-.022, .150, .43, 0), (-.012, .165, .45, 0), (.010, .165, .45, 0), (.016, .150, .43, 0)], brass(), 56, 2.0)
        face = phones.loft("MirrorFace", [(.0165, .146, .425, 0), (.0170, .145, .424, 0)], silver, 56, 2.0)
        del frame, face
        bpy.context.view_layer.update()
        stand = Matrix.Translation((far * math.cos(b), far * math.sin(b), 1.42)) @ Matrix.Rotation(b - math.pi / 2 + math.radians((14, -20, 9, -12, 22, -8, 16, -18)[i]), 4, "Z") @ Matrix.Rotation(math.pi / 2, 4, "X")
        for obj in set(bpy.data.objects) - before:
            obj.matrix_world = stand @ obj.matrix_world
        x, y = far * math.cos(b), far * math.sin(b)
        cylinder("Pivot", (x, y, .46), .016, .92, brass(), segments=20)
        lathe("PivotFoot", (x, y), [(.0, .0), (.13, .0), (.12, .025), (.03, .05), (.0, .05)], brass(), 36)
        cylinder("PivotTop", (x, y, 1.92), .012, .12, brass(), segments=16)
        skull((x, y, 1.97), math.degrees(b) - 90 + 180, .95, 6)
    # A shallow dome, and one lamp in a brass case with a slot cut in it
    rings, segments = 12, 64
    verts = [((R + .5) * math.cos(math.pi / 2 * r / rings) * math.cos(math.tau * s / segments), (R + .5) * math.cos(math.pi / 2 * r / rings) * math.sin(math.tau * s / segments), H - .06 + 1.25 * math.sin(math.pi / 2 * r / rings)) for r in range(rings + 1) for s in range(segments)]
    mesh_object("Dome", verts, [(r * segments + s, r * segments + (s + 1) % segments, (r + 1) * segments + (s + 1) % segments, (r + 1) * segments + s) for r in range(rings) for s in range(segments)], set_shells, True)
    lx, ly = -.62, 1.28
    lathe("LampPost", (lx, ly), [(.0, 0), (.20, .0), (.19, .03), (.05, .07), (.035, .5), (.05, .92), (.13, .96), (.13, .985), (.0, .985)], stone, 40)
    lathe("LampCase", (lx, ly), [(.0, .985), (.10, .985), (.10, 1.25), (.06, 1.29), (.03, 1.33), (.0, 1.33)], brass(), 48)
    a = math.atan2(-ly, -lx)
    slot = box("LampSlot", (.099, -.018, 1.03), (.102, .018, 1.21), plain("LampSlot", (1, .80, .46), .3, emission=24), 1, bevel=0)
    slot.location, slot.rotation_euler.z = (lx, ly, 0), a + .5
    beam = light("SlotBeam", "SPOT", (lx + .12 * math.cos(a + .5), ly + .12 * math.sin(a + .5), 1.12), 60, (1, .80, .50), .01, target=(lx + 3 * math.cos(a + .5), ly + 3 * math.sin(a + .5), 1.0))
    beam.data.spot_size = math.radians(24)
    tube("Chain", [(0, 0, 4.4), (0, 0, 3.05)], .008, iron, 3)
    place("Lantern_01", (0, 0, 2.62), 0, 1.0)
    power = .55 if open_doors else 1
    light("RoundLamp", "POINT", (0, 0, 2.60), 150 * power, (1, .80, .56), .06)
    light("RoundLow", "POINT", (.5, -.5, .5), 16 * power, (1, .60, .30), .10)
    light("SkullGlow", "AREA", (0, 0, 1.9), 30 * power, (.96, .84, .66), 1.2, target=(0, 0, 4))
    kit.sky("rogland_moonlit_night", .01)


# ---------------------------------------------------------------------- THE DOCK


def dock():
    deck, post = kit.haven_material("wood_floor_deck", (.52, .62, .58), 1.0), kit.haven_material("weathered_planks", (.62, .50, .38), 1.0)
    paint = kit.haven_material("wood_peeling_paint_weathered", (.24, .40, .36), 1.0)
    for i in range(34):
        y0 = -4.6 + i * .15
        box("Plank", (-2.3, y0, -.04), (2.3, y0 + .142, 0), deck, 1.6, "x", .004)
    for i in range(24):
        y0 = .5 + i * .15
        box("Plank", (-1.25, y0, -.04), (1.25, y0 + .142, 0), deck, 1.6, "x", .004)
    for i in range(40):
        y0 = -4.6 - (i + 1) * .15
        box("Plank", (-.8, y0, -.04), (.8, y0 + .142, 0), deck, 1.6, "x", .004)
    for x, y in ((-1.3, 4.0), (1.3, 4.0), (-1.3, 2.2), (1.3, 2.2), (-2.35, .4), (2.35, .4), (-2.35, -2.1), (2.35, -2.1), (-2.35, -4.6), (2.35, -4.6)):
        cylinder("Pile", (x, y, -.35), .085, 1.7, post, segments=20)
        cylinder("PileCap", (x, y, .505), .095, .02, post, segments=20)
    for a, b in (((-1.3, 4.0), (-1.3, 2.2)), ((1.3, 4.0), (1.3, 2.2)), ((-2.35, .4), (-2.35, -2.1)), ((2.35, .4), (2.35, -2.1)), ((-2.35, -2.1), (-2.35, -4.6)), ((2.35, -2.1), (2.35, -4.6))):
        tube("Rope", [(*a, .42), ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, .22), (*b, .42)], .014, plain("Rope", (.40, .29, .16), .9), 4)
    mesh_object("Lake", [(-400, -9, -.75), (400, -9, -.75), (400, 420, -.75), (-400, 420, -.75)], [(0, 1, 2, 3)], ripples(), False)
    # Two chairs at the end, with one bowl and two spoons between them
    place("painted_wooden_chair_01", (-.72, 2.55, 0), 196, 1.0)
    place("painted_wooden_chair_01", (.72, 2.55, 0), 164, 1.0)
    place("side_table_01", (0, 2.45, 0), 0, .9)
    t = .55 * .9
    dish, fruit, crumb = plain("Stoneware", (.44, .22, .10), .25), plain("ApplesBaked", (.42, .20, .05), .3), plain("CrispTop", (.40, .23, .09), .9)
    lathe("Crisp", (0, 2.45), [(.0, t), (.085, t), (.135, t + .06), (.142, t + .07), (.132, t + .07), (.10, t + .03), (.0, t + .03)], dish, 56)
    cylinder("Apples", (0, 2.45, t + .052), .122, .02, fruit, segments=48)
    for _ in range(190):
        a, r = pick.uniform(0, 6.3), .118 * pick.random() ** .5
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=pick.uniform(.005, .012), location=(r * math.cos(a), 2.45 + r * math.sin(a), t + .066 + pick.uniform(0, .008)))
        bpy.context.active_object.data.materials.append(crumb)
    steel = plain("SpoonSteel", (.70, .69, .66), .2, 1)
    for s in (-1, 1):
        tube("Spoon", [(s * .05, 2.42, t + .075), (s * .11, 2.36, t + .10), (s * .17, 2.30, t + .115)], .004, steel, 4)
    place("Lantern_01", (-1.12, 1.55, 0), 20, 1.1)
    light("DockLantern", "POINT", (-1.02, 1.45, .55), 48, (1, .60, .28), .05)
    # The telephone with its loudspeaker, on a long cord from the porch
    place("wooden_crate_01", (1.70, -.55, 0), 12, 1.0)
    bpy.context.view_layer.update()
    top = max((o.matrix_world @ Vector(c)).z for o in bpy.data.objects if "crate" in o.name and o.type == "MESH" and not o.hide_render for c in o.bound_box)
    print("CRATE", round(top, 3))
    phones.desk_phone((1.62, -.60, top), -112)
    box("Speaker", (1.80, -.50, top), (1.94, -.36, top + .13), plain("SpeakerCase", (.60, .56, .46), .5), 1, bevel=.014)
    for k in range(6):
        box("SpeakerSlot", (1.796, -.49 + k * .02, top + .03), (1.80, -.48 + k * .02, top + .10), plain("Void", (.002, .002, .002), 1), 1, bevel=0)
    tube("PhoneCord", [(1.75, -.7, top * .5), (1.95, -1.2, .02), (1.6, -2.6, .015), (.9, -4.2, .015), (.5, -9, .02)], .006, plain("Cord", (.05, .04, .03), .7), 3)
    # The shore: firs, a cabin with its lamps lit, and a string of bulbs
    grass = kit.haven_material("sparse_grass", (.40, .70, .34), 1.2)
    mesh_object("Bank", [(-120, -90, 2.6), (120, -90, 2.6), (120, -8, -.9), (-120, -8, -.9), (120, -18, .15), (-120, -18, .15)], [(5, 4, 2, 3), (0, 1, 4, 5)], grass, False, [(0, 0), (90, 0), (90, 62), (0, 62), (90, 54), (0, 54)])
    log = kit.haven_material("wood_cabinet_worn_long", (.62, .44, .30), 1.0)
    box("Cabin", (3.2, -27, 0), (12.2, -21.4, 3.6), log, 2.2, "x", 0)
    mesh_object("CabinRoof", [(2.6, -20.2, 3.35), (12.8, -20.2, 3.35), (12.8, -24.2, 5.6), (2.6, -24.2, 5.6)], [(0, 1, 2, 3)], kit.haven_material("roof_slates_02", (.34, .30, .28), 1.0), False, [(0, 0), (6, 0), (6, 2.4), (0, 2.4)], .1)
    glow = plain("CabinGlow", (1, .62, .28), .4, emission=5)
    for x in (4.4, 6.6, 10.0):
        box("CabinWindow", (x, -21.42, 1.3), (x + 1.1, -21.36, 2.4), glow, 1, bevel=0)
        for k in (0, .52, 1.04):
            box("CabinBar", (x + k, -21.35, 1.3), (x + k + .06, -21.32, 2.4), post, 1)
    light("CabinSpill", "AREA", (7, -20.6, 2.2), 130, (1, .64, .32), 3, target=(5, -14, 0))
    for i in range(22):
        x = -2.6 + i * .62
        z = 3.0 - 1.0 * math.sin(math.pi * (i % 11) / 10)
        inn.bulb(x, -10.5 - .1 * i, z + .4, .045, (1, .64, .30), 26)
    for x in (-2.8, 4.0, 11.0):
        cylinder("BulbPole", (x, -10.6 - .1 * (x + 2.8) / .62, 1.4), .05, 4.4, post, segments=14)
    light("BulbGlow", "AREA", (3.4, -11, 3.0), 120, (1, .66, .34), 6, target=(1.5, -4, 0))
    trees = [conifer(f"DockTree{i}", h, i + 120) for i, h in enumerate((9, 12, 15))]
    spots = [(pick.uniform(-70, 70), -pick.uniform(24, 70)) for _ in range(240)] + [(s * pick.uniform(15, 60), -pick.uniform(12, 26)) for _ in range(40) for s in (-1, 1)]
    far = [(pick.uniform(-390, 390), 425 + pick.uniform(0, 80)) for _ in range(900)]
    for x, y in spots + far:
        if 1 < x < 14 and y > -29:
            continue
        clone = bpy.data.objects.new("Fir", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z = (x, y, max(-.5, (-y - 18) * .034) if y < 0 else -3.0 + (y - 425) * .3), pick.uniform(0, 6)
        clone.scale = [pick.uniform(.75, 1.25)] * 3
        bpy.context.collection.objects.link(clone)
    for tree in trees:
        tree.location.z = -90
    ridge = [(x * 10 - 400, 470 + 45 * k, -6 + k * range_top(x / 4, 14)) for k in range(4) for x in range(81)]
    mesh_object("Ridge", ridge, [(k * 81 + i, k * 81 + i + 1, k * 81 + i + 82, k * 81 + i + 81) for k in range(3) for i in range(80)], plain("RidgeBlue", (.030, .034, .060), 1), True)
    light("DuskFill", "AREA", (0, 3.0, 4.0), 95, (.86, .74, .92), 4.0, target=(0, -2, 0))
    light("DeckGlow", "AREA", (0, -4.4, 3.6), 85, (1, .72, .44), 2.4, target=(0, -1.0, .8))
    kit.sky("qwantani_dusk_2_puresky", .50, 60, (1, .80, .84))
    del paint


def ripples():
    material = plain("LakeDusk", (.012, .016, .030), .05)
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    if not shader.inputs["Normal"].is_linked:
        coords, stretch = nodes.new("ShaderNodeTexCoord"), nodes.new("ShaderNodeMapping")
        stretch.inputs["Scale"].default_value = (.5, 1.5, 1)
        wave, bump = nodes.new("ShaderNodeTexNoise"), nodes.new("ShaderNodeBump")
        wave.inputs["Scale"].default_value, wave.inputs["Detail"].default_value = 1.5, 3
        bump.inputs["Strength"].default_value, bump.inputs["Distance"].default_value = .16, .10
        links.new(coords.outputs["Object"], stretch.inputs[0])
        links.new(stretch.outputs[0], wave.inputs["Vector"])
        links.new(wave.outputs[0], bump.inputs["Height"])
        links.new(bump.outputs[0], shader.inputs["Normal"])
    return material


BUILD = {"drive": drive, "museum": museum, "workshop": workshop, "parlor": parlor, "walls": walls, "skulls": skulls, "daylight": lambda: skulls(True), "dock": dock}
LOOKS = {"drive": ((0, 0, 2.6), (0, -30, -1), (6, -5, 1.4), (-6, -5, 1.4)), "museum": ((0, 6, 1.35), (-4, 3.0, 1.2), (4, 3.0, .9), (0, 0, 1.4)), "workshop": ((-.3, 5, 1.2), (-3.2, 3.2, 1.2), (3.2, 2.6, 1.0), (-1.4, 0, 1.3)),
         "parlor": ((0, 4, 1.2), (-2.6, 1.9, 1.2), (2.6, 1.9, .9), (0, 0, 1.4)), "chair": ((0, 2.8, .95), (.98, 2.7, .7), (-2, 2, 1.0), (2, 1, 1.0)), "walls": ((0, 4, 1.0), (-.46, .5, 1.2), (.46, .2, 1.3), (0, -3, 1.2)),
         "skulls": ((0, 3, 1.7), (3, 0, 1.7), (-2, 2, 2.4), (0, -3, 1.0)), "daylight": ((0, 3, 1.5), (3, 0, 1.5)), "dock": ((0, 6, 1.2), (6, 0, 1.0), (0, -8, 1.3), (-6, 1, 1.0))}
PAPERS = {"wages": (("wages", 0, 0, .56, .379, 1),), "letter": (("letter", 0, 0, .28, .36, -2),)}


def main():
    tent.phones = phones
    args = sys.argv[sys.argv.index("--") + 1:]
    mode, wanted = args[0], args[1:]
    if mode == "papers":
        tent.PAPERS.update(PAPERS)
        kit.reset()
        tent.papers(wanted or list(PAPERS))
        print("ROOM_OK", mode)
        return
    for name, places in SETS.items():
        if wanted and name not in wanted:
            continue
        kit.reset()
        shells._grown.clear()
        shells._skull.clear()
        pick.seed(69)
        inn.pick.seed(47)
        BUILD[name]()
        for obj in bpy.data.objects:
            if "_wire" in obj.name:
                obj.hide_render = True
        finish_lights()
        if mode == "phones":
            light("PhoneGlow", "AREA", (.2, 4.5, 1.7), 9, (1, .84, .62), .35, target=(.66, 5.06, .85))
            phones.close_up("phone_museum", (.30, 4.42, 1.28), (.62, 5.06, .84), 34)
            continue
        final = mode == "pano"
        kit.cycles({"preview": 12, "draft": 32, "pano": 80}[mode])
        for key, eye in places.items():
            if mode == "preview":
                for index, look in enumerate(LOOKS.get(key, LOOKS[name])):
                    kit.camera(eye, look, 19)
                    kit.render(os.path.join(kit.WORK, "previews", f"finale_{key}_{index}.png"), 768, 432)
                continue
            kit.camera(eye, panorama=True)
            kit.render(os.path.join(kit.WORK, "final" if final else "draft", f"finale_{key}.png"), 8192 if final else 2048, 4096 if final else 1024)
    print("ROOM_OK", mode)


if __name__ == "__main__":
    main()
