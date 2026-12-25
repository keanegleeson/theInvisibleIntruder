"""The Red Barn Guesthouse: the yard, the dance floor, the hayloft, and the cellar under it all.

blender -b --python tools/blender/room_barn.py -- preview | draft | pano | papers | horse [names...]
The barn door is in the south wall (y = 0). The whitewashed milk house stands across the yard at y = -17.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
import phones
import room_tent as tent
from kit import box, cylinder, light, place, plain, text
from mathutils import Matrix, Vector
from room_tent import PAGES, conifer, finish_lights, lathe, mesh_object, picture, tube

BARN = {"yard": (0.6, -8.5, 1.58), "floor": (0.2, 7.2, 1.55), "loft": (0.35, 3.0, 4.95)}
AFTER = {"yard2": (0.6, -8.5, 1.58)}
CELLAR = {"cellar": (0.0, -0.35, 1.45)}
LOFT = 3.35
pick = random.Random(46)
PEAK = math.radians(-28)


def roofline(x):
    x = abs(x)
    return 6.6 + (3.7 - x) / 3.7 * 1.5 if x < 3.7 else 4.1 + (5.3 - x) / 1.6 * 2.5


def straw_material():
    name = "StrawPage"
    if name in kit._materials:
        return kit._materials[name]
    material = plain(name, (1, 1, 1), .9)
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    image, bump = nodes.new("ShaderNodeTexImage"), nodes.new("ShaderNodeBump")
    image.image = bpy.data.images.load(os.path.join(PAGES, "straw.png"))
    bump.inputs["Strength"].default_value, bump.inputs["Distance"].default_value = .9, .02
    links.new(image.outputs[0], shader.inputs["Base Color"])
    links.new(image.outputs[0], bump.inputs["Height"])
    links.new(bump.outputs[0], shader.inputs["Normal"])
    return material


def ridge(a, r):
    """Height of the mountain at an angle and distance from the yard."""
    off = math.degrees(a - PEAK)
    rise = max(0, min(1, (r - 48) / 70))
    return (47 * math.exp(-(off / 21) ** 2) + 17 * math.exp(-((off - 34) / 15) ** 2) + 14 * math.exp(-((off + 33) / 14) ** 2) + .9 * math.sin(off * .8 + r * .05)) * rise ** 1.4 - 1


def bale(x, y, z, turn=0.0, stood=False):
    w, d, h = (.46, .24, .36) if not stood else (.24, .18, .92)
    parts = [box("Bale", (-w, -d, 0), (w, d, h), straw_material(), .8, bevel=.03)]
    twine = plain("Twine", (.30, .20, .09), .9)
    for s in (-.22, .22):
        parts.append(box("Twine", (s - .006, -d - .003, -.002), (s + .006, d + .003, h + .004), twine, 1, bevel=0))
    for part in parts:
        part.location, part.rotation_euler.z = (x, y, z), math.radians(turn)


def loose_straw(count, x0, x1, y0, y1, z):
    """Scattered stalks, built as one mesh."""
    verts, faces = [], []
    for _ in range(count):
        x, y, a, l, w = pick.uniform(x0, x1), pick.uniform(y0, y1), pick.uniform(0, math.pi), pick.uniform(.06, .22), .0022
        c, s, up = math.cos(a), math.sin(a), pick.uniform(.002, .02)
        b = len(verts)
        verts += [(x - s * w, y + c * w, z + .003), (x + s * w, y - c * w, z + .003), (x + c * l + s * w, y + s * l - c * w, z + up), (x + c * l - s * w, y + s * l + c * w, z + up)]
        faces.append((b, b + 1, b + 2, b + 3))
    mesh_object("LooseStraw", verts, faces, plain("Stalk", (.52, .36, .13), .8), False)


def boards(name, y, thick, material, openings, width=.235):
    """A gable end of vertical boards cut to the roof, leaving openings (x0, x1, z0, z1)."""
    x = -5.0
    while x < 5.0:
        a, b = x, min(5.0, x + width)
        middle = (a + b) / 2
        spans = [(0, roofline(middle) - .04)]
        for x0, x1, z0, z1 in openings:
            if x0 <= middle <= x1:
                spans = [piece for low, high in spans for piece in ((low, min(high, z0)), (max(low, z1), high)) if piece[1] - piece[0] > .02]
        push = pick.uniform(-.006, .006)
        for low, high in spans:
            box(name, (a + .003, y - thick / 2 + push, low), (b - .003, y + thick / 2 + push, high), material, 1.7, "z", .003)
        x += width


def horseshoe(x, y, z, size=.065, flat=False, turn=0.0, material=None, depth=.007):
    points = [(size * math.cos(a) * .92, size * 1.12 * math.sin(a)) for a in [math.radians(-235 + 290 * i / 14) for i in range(15)]]
    c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn))
    if flat:
        path = [(x + px * c - py * s, y + px * s + py * c, z) for px, py in points]
    else:
        path = [(x, y + px, z - py) for px, py in points]
    return tube("Horseshoe", path, depth, material or plain("OldIron", (.10, .085, .075), .5, .8), 3)


def bulbs(points, power=5.0, colour=(1, .66, .34)):
    tube("BulbWire", points, .006, plain("Iron", (.05, .048, .045), .5, .8), 3)
    glow = plain("WarmBulb", colour, .3, emission=22)
    for index, (x, y, z) in enumerate(points[1:-1]):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, radius=.03, location=(x, y, z - .05))
        bpy.context.active_object.data.materials.append(glow)
        if index % 2 == 0:
            light("StringBulb", "POINT", (x, y, z - .06), power, colour, .04)


def sagging(a, b, drop, count=10):
    a, b = Vector(a), Vector(b)
    return [tuple(a.lerp(b, i / count) - Vector((0, 0, drop * math.sin(math.pi * i / count)))) for i in range(count + 1)]


def shell():
    red = kit.haven_material("wood_peeling_paint_weathered", (.62, .085, .06), 1.0)
    brown = kit.haven_material("weathered_planks", (.72, .50, .32), 1.0)
    beam = kit.haven_material("wood_table_001", (.52, .34, .20), 1.0)
    white = kit.haven_material("white_planks_clean", (.86, .82, .74), 1.0)
    door, window = (-1.4, 1.4, 0, 2.95), (-1.15, 1.15, 4.15, 6.1)
    boards("FrontRed", -.03, .03, red, (door, window))
    boards("FrontIn", .02, .03, brown, (door, window))
    boards("BackIn", 11.98, .03, brown, ())
    boards("BackRed", 12.03, .03, red, ())
    for x, side in ((-5, -1), (5, 1)):
        kit.wall(f"SideIn{x}", "x", x, (0, 12), 4.15, .03, brown, tile=1.7)
        kit.wall(f"SideRed{x}", "x", x + side * .05, (0, 12), 4.15, .03, red, tile=1.7)
    shingles, under = kit.haven_material("roof_slates_02", (.34, .30, .28), 1.0), kit.haven_material("weathered_planks", (.60, .42, .28), 1.0)
    profile = [(-5.45, 3.85), (-3.7, 6.62), (0, 8.14), (3.7, 6.62), (5.45, 3.85)]
    for material, lift in ((under, 0), (shingles, .06)):
        for (x0, z0), (x1, z1) in zip(profile, profile[1:]):
            run = math.hypot(x1 - x0, z1 - z0)
            mesh_object("Roof", [(x0, -.5, z0 + lift), (x1, -.5, z1 + lift), (x1, 12.5, z1 + lift), (x0, 12.5, z0 + lift)], [(0, 1, 2, 3)], material, False, [(0, 0), (0, run / 1.7), (7.6, run / 1.7), (7.6, 0)])
    # Frame: posts, ties and rafters
    for y in (.16, 3.0, 5.6, 8.6, 11.84):
        for x in (-4.86, 4.86):
            box("Post", (x - .1, y - .1, 0), (x + .1, y + .1, 4.1), beam, 1.4)
        if y not in (.16,):
            box("Tie", (-5, y - .1, 4.0), (5, y + .1, 4.2), beam, 1.6, "x") if y > 5.6 else None
    for y in (0.3, 1.6, 2.9, 4.2, 5.5, 6.8, 8.1, 9.4, 10.7, 11.8):
        for (x0, z0), (x1, z1) in zip(profile, profile[1:]):
            tube("Rafter", [(x0 * .985, y, z0 - .06), ((x0 + x1) / 2 * .985, y, (z0 + z1) / 2 - .06), (x1 * .985, y, z1 - .06)], .055, beam, 2)
    # Trim outside
    for a, b in (((-1.55, -.09, 0), (-1.4, -.04, 3.1)), ((1.4, -.09, 0), (1.55, -.04, 3.1)), ((-1.55, -.09, 2.95), (1.55, -.04, 3.1)), ((-1.28, -.09, 4.02), (-1.15, -.04, 6.22)), ((1.15, -.09, 4.02), (1.28, -.04, 6.22)),
                 ((-1.28, -.09, 6.1), (1.28, -.04, 6.23)), ((-1.34, -.16, 4.02), (1.34, -.02, 4.15)), ((-5.12, -.09, 0), (-4.96, -.04, 4.2)), ((4.96, -.09, 0), (5.12, -.04, 4.2))):
        box("Trim", a, b, white, 1.5)
    for side in (-1, 1):
        x0 = side * 1.5 if side > 0 else -2.95
        box("DoorLeaf", (x0, -.16, .06), (x0 + 1.45, -.11, 2.95), red, 1.7, "z")
        for z in (.12, 1.45, 2.78):
            box("DoorRail", (x0, -.19, z), (x0 + 1.45, -.16, z + .14), white, 1.5, "x")
        for z0, z1 in ((.26, 1.45), (1.59, 2.78)):
            brace = box("DoorBrace", (-.86, -.012, -.06), (.86, .012, .06), white, 1.5, "x")
            brace.location, brace.rotation_euler.y = (x0 + .725, -.175, (z0 + z1) / 2), side * math.atan2(z1 - z0, 1.3)
    picture("BarnSign", "barn_sign", (0, -.12, 3.56), 2.7, .756)
    # Hayloft floor over the front half, with a rail and a ladder
    box("LoftFloor", (-5, .05, LOFT - .05), (5, 5.7, LOFT), brown, 1.7, "x", 0)
    for i in range(9):
        box("Joist", (-4.9 + i * 1.22, .05, LOFT - .22), (-4.8 + i * 1.22, 5.7, LOFT - .05), beam, 1.5, "y")
    box("LoftBeam", (-5, 5.55, LOFT - .34), (5, 5.75, LOFT - .02), beam, 1.6, "x")
    for x in (-1.9, 1.9):
        box("LoftPost", (x - .1, 5.55, 0), (x + .1, 5.75, LOFT - .3), beam, 1.4)
    for z in (LOFT + .5, LOFT + .95):
        box("LoftRail", (-1.9, 5.62, z), (5, 5.68, z + .07), beam, 1.4, "x")
    for x in (-1.9, -.2, 1.5, 3.2, 4.8):
        box("LoftBaluster", (x - .035, 5.6, LOFT), (x + .035, 5.7, LOFT + 1.05), beam, 1)
    for x in (-3.02, -2.52):
        tube("LadderRail", [(x, 6.55, 0), (x, 6.2, 1.8), (x, 5.78, 4.3)], .032, beam, 3)
    for i in range(12):
        t = (i + .6) / 12
        cylinder("Rung", (-2.77, 6.55 - .74 * t, 4.05 * t), .019, .52, beam, "x", 12)


def floor():
    planks = kit.haven_material("wood_planks_dirt", (.86, .62, .42), 1.0)
    oak = kit.haven_material("wood_table_001", (.66, .42, .25), 1.0)
    brown = kit.haven_material("weathered_planks", (.72, .50, .32), 1.0)
    iron, brass = plain("OldIron", (.10, .085, .075), .5, .8), plain("Brass", (.72, .48, .18), .28, 1)
    box("BarnFloor", (-5, 0, -.06), (5, 12, 0), planks, 1.9, "y", 0)
    loose_straw(900, -4.8, 4.8, .3, 11.8, 0)
    loose_straw(900, -4.8, -2.6, 8.8, 11.8, 0)
    # The guest table: an open guest book and an empty strongbox
    box("TableTop", (2.35, 7.35, .73), (3.75, 9.35, .775), oak, 1.2, "y", .008)
    for x, y in ((2.47, 7.5), (3.63, 7.5), (2.47, 9.2), (3.63, 9.2)):
        box("TableLeg", (x - .04, y - .04, 0), (x + .04, y + .04, .73), oak, 1)
    for z in (.61,):
        box("Apron", (2.45, 7.47, z), (3.65, 9.23, .73), oak, 1.2, "y")
    leather = plain("BookLeather", (.16, .035, .025), .5)
    cover = box("BookCover", (-.33, -.235, 0), (.33, .235, .018), leather, 1)
    cover.location, cover.rotation_euler.z = (2.80, 8.05, .776), math.radians(-84)
    leaves = box("BookLeaves", (-.31, -.215, 0), (.31, .215, .022), plain("PageEdge", (.72, .64, .48), .8), 1)
    leaves.location, leaves.rotation_euler.z = (2.80, 8.05, .792), math.radians(-84)
    picture("GuestBook", "guestbook", (2.80, 8.05, .8155), .62, .42, -84, True)
    tin = plain("Strongbox", (.045, .085, .065), .4, .6)
    for a, b in (((-.17, -.12, 0), (.17, .12, .006)), ((-.17, -.12, 0), (-.162, .12, .12)), ((.162, -.12, 0), (.17, .12, .12)), ((-.17, -.12, 0), (.17, -.112, .12)), ((-.17, .112, 0), (.17, .12, .12)), ((-.17, .115, .12), (.17, .125, .33))):
        part = box("DeedBox", a, b, tin, 1, bevel=.002)
        part.location, part.rotation_euler.z = (2.84, 8.82, .776), math.radians(-78)
    mint = plain("Peppermint", (.86, .80, .76), .25)
    cylinder("Mint", (2.83, 8.80, .789), .012, .008, mint, segments=20)
    place("Lantern_01", (3.45, 8.35, .776), 20, 1.0)
    light("TableLantern", "POINT", (3.40, 8.30, 1.02), 45, (1, .60, .28), .05)
    for x, y, turn in ((1.95, 7.9, -80), (3.1, 9.95, 180), (3.0, 6.75, 8)):
        place("painted_wooden_chair_01", (x, y, 0), turn)
    # Tack wall, west: collars, rope and a row of shoes with one gone
    box("TackBoard", (-4.86, 6.15, 1.42), (-4.82, 8.35, 1.62), oak, 1.2, "y")
    box("TackBoard2", (-4.86, 6.15, 2.0), (-4.82, 8.35, 2.14), oak, 1.2, "y")
    for i in range(7):
        y = 6.4 + i * .28
        cylinder("Nail", (-4.80, y, 1.60), .005, .05, iron, "x", 8)
        if i == 4:
            continue
        horseshoe(-4.79, y, 1.51, material=plain("WornIron", (.34, .31, .28), .38, .9))
    rope = plain("Rope", (.36, .26, .14), .9)
    for y, r, thick in ((6.55, .19, .016), (7.05, .16, .013), (7.75, .24, .045), (8.15, .20, .014)):
        material = rope if thick < .03 else plain("Harness", (.10, .045, .022), .5)
        for k in range(3 if thick < .03 else 1):
            tube("Tack", [(-4.78 + k * .012, y + (r - k * .012) * math.sin(a) * .72, 2.05 - r + (r - k * .01) * math.cos(a)) for a in [math.tau * i / 16 for i in range(17)]], thick, material, 4)
    place("rubber_boots", (-4.45, 8.3, 0), 100)
    place("wooden_bucket_01", (-4.4, 6.35, 0), 20)
    # Stalls, north-west
    for y in (8.75, 10.3):
        for i in range(5):
            box("StallBoard", (-4.95, y - .02, .1 + i * .24), (-2.95, y + .02, .32 + i * .24), brown, 1.6, "x")
        box("StallPost", (-3.0, y - .07, 0), (-2.86, y + .07, 1.75), oak, 1.2)
    for x, y, z, t in ((-4.3, 9.4, 0, 4), (-4.2, 9.95, 0, 0), (-4.35, 9.65, .36, 92), (-4.3, 11.1, 0, 80), (-3.7, 11.3, 0, 86), (-4.0, 11.2, .36, 2)):
        bale(x, y, z, t)
    # The dance floor's north end: a small stage, an upright piano and a stove
    box("Stage", (-1.9, 10.55, 0), (3.6, 11.9, .22), planks, 1.6, "x")
    wood, ivory, ebony = kit.haven_material("wood_table_001", (.42, .20, .10), .8), plain("Ivory", (.80, .74, .60), .3), plain("Ebony", (.01, .01, .01), .25)
    px, py, pz = 1.15, 11.45, .22
    box("PianoBody", (px - .74, py - .06, pz), (px + .74, py + .30, pz + 1.22), wood, 1.1, "x", .012)
    box("PianoLid", (px - .77, py - .09, pz + 1.22), (px + .77, py + .32, pz + 1.25), wood, 1, "x")
    box("PianoShelf", (px - .74, py - .32, pz + .60), (px + .74, py - .04, pz + .68), wood, 1, "x")
    for x in (px - .74, px + .69):
        box("PianoCheek", (x, py - .32, pz + .56), (x + .05, py, pz + .80), wood, 1)
        box("PianoLeg", (x, py - .31, pz), (x + .05, py - .25, pz + .60), wood, 1)
    box("Keys", (px - .67, py - .30, pz + .68), (px + .67, py - .14, pz + .70), ivory, 1, bevel=0)
    for i in range(52):
        x = px - .67 + 1.34 * i / 52
        box("KeyGap", (x - .0006, py - .30, pz + .7), (x + .0006, py - .14, pz + .7006), ebony, 1, bevel=0)
        if i % 7 in (0, 1, 3, 4, 5):
            box("Black", (x + .019, py - .24, pz + .70), (x + .032, py - .14, pz + .712), ebony, 1, bevel=0)
    box("MusicDesk", (px - .34, py - .10, pz + .84), (px + .34, py - .085, pz + 1.10), wood, 1, "x")
    page = plain("SheetMusic", (.80, .72, .54), .8)
    for x in (-.12, .12):
        box("Sheet", (px + x - .11, py - .112, pz + .86), (px + x + .11, py - .108, pz + 1.14), page, 1, bevel=0)
    place("wooden_stool_01", (px, py - .72, pz), 10)
    for x in (px - .55, px + .55):
        lathe("PianoCandle", (x, py + .1), [(.0, pz + 1.25), (.045, pz + 1.25), (.02, pz + 1.27), (.012, pz + 1.31), (.012, pz + 1.44), (.0, pz + 1.44)], brass, 20)
    place("barrel_stove", (4.05, 11.0, 0), 200, 1.0)
    light("StoveGlow", "POINT", (3.75, 10.65, .5), 18, (1, .40, .12), .12)
    cylinder("Flue", (4.12, 11.1, 3.2), .075, 5.0, iron)
    for x, y, t in ((4.35, 6.2, 92), (4.35, 5.0, 88), (-4.3, 4.3, 90), (-4.3, 3.2, 86)):
        bale(x, y, 0, t)
    bale(4.35, 5.6, .36, 90)
    place("wine_barrel_01", (2.6, 2.2, 0), 0, 1.0)
    place("wine_barrel_01", (3.7, 1.5, 0), 70, 1.0)
    place("hand_truck", (-4.1, 1.4, 0), 40)
    place("rusted_spade_01", (-4.75, 2.3, .02), 90)
    place("spinning_wheel_01", (-3.0, 1.2, 0), 25)
    place("painted_wooden_bench", (-1.2, 11.25, .22), 0)
    # Strings of bulbs over the floor, and bunting along the loft
    bulbs(sagging((-4.7, 6.0, 3.9), (4.7, 9.0, 3.9), .5), 8)
    bulbs(sagging((4.7, 6.2, 3.9), (-4.7, 11.4, 3.9), .55), 8)
    flags = [plain("FlagRed", (.42, .05, .04), .8), plain("FlagCream", (.70, .62, .46), .8), plain("FlagTeal", (.06, .24, .25), .8)]
    line = sagging((-1.8, 5.78, 3.0), (4.9, 5.78, 3.0), .22, 22)
    tube("BuntingCord", line, .005, rope, 3)
    for i, (x, y, z) in enumerate(line[1:-1]):
        mesh_object("Flag", [(x - .10, y, z), (x + .10, y, z), (x + pick.uniform(-.02, .02), y + pick.uniform(-.03, .03), z - .24)], [(0, 1, 2)], flags[i % 3], False)
    light("FloorFill", "AREA", (0, 8.2, 5.6), 330, (1, .78, .54), 2.6, target=(0, 8.6, 0))
    light("UnderLoft", "POINT", (.6, 2.9, 2.7), 90, (1, .64, .34), .10)
    light("StageGlow", "AREA", (1.0, 9.0, 3.4), 130, (1, .70, .42), .6, target=(1.1, 11.5, 1))
    light("TackGlow", "AREA", (-2.9, 7.3, 3.1), 110, (1, .72, .46), .6, target=(-4.9, 7.3, 1.6))
    light("RoofBlue", "AREA", (0, 9.0, 4.6), 50, (.50, .66, 1.0), 3.0, target=(0, 9, 8))


def loft():
    oak, brass = kit.haven_material("wood_table_001", (.66, .42, .25), 1.0), plain("Brass", (.72, .48, .18), .28, 1)
    black, iron = plain("Japan", (.018, .018, .020), .32, .5), plain("OldIron", (.10, .085, .075), .5, .8)
    loose_straw(1600, -4.6, 4.6, .3, 5.5, LOFT)
    for x, y, z, t in ((2.6, .75, 0, 3), (3.55, .75, 0, 0), (3.1, .75, .36, 2), (4.3, 1.8, 0, 90), (4.3, 2.8, 0, 88), (4.3, 2.3, .36, 92), (4.3, 1.4, .36, 90), (4.3, 2.0, .72, 88), (-2.7, .7, 0, 2), (-3.4, .75, .0, 0), (-3.0, .72, .36, -3),
                       (4.2, 4.2, 0, 86), (3.6, 4.9, 0, 4), (4.2, 4.6, .36, 40)):
        bale(x, y, LOFT + z, t)
    # A magic lantern, trained on the white wall across the yard
    cx, cy, top = -.62, 1.30, LOFT + .66
    place("wooden_crate_02", (cx, cy + .02, LOFT), 2, 1.0)
    box("LanternShelf", (cx - .32, cy - .46, top - .04), (cx + .32, cy + .46, top), oak, 1, "y")
    for x, y in ((-.28, -.42), (.28, -.42), (-.28, .42), (.28, .42)):
        box("ShelfLeg", (cx + x - .025, cy + y - .025, LOFT), (cx + x + .025, cy + y + .025, top - .04), oak, 1)
    box("LanternBody", (cx - .11, cy - .10, top + .05), (cx + .11, cy + .24, top + .36), black, 1, bevel=.012)
    for z in (.05, .35):
        box("LanternBand", (cx - .118, cy - .108, top + z), (cx + .118, cy + .248, top + z + .016), brass, 1)
    lathe("Chimney", (cx, cy + .09), [(.062, top + .36), (.062, top + .43), (.045, top + .45), (.045, top + .50), (.075, top + .505), (.05, top + .53), (.0, top + .53)], black, 28)
    for y, r, l in ((-.16, .062, .12), (-.25, .072, .07), (-.32, .055, .09)):
        cylinder("Barrel", (cx, cy + y, top + .20), r, l, brass, "y", 40)
    cylinder("Lens", (cx, cy - .366, top + .20), .046, .006, plain("LensGlow", (1, .84, .60), .1, emission=5), "y", 40)
    box("SlideFrame", (cx - .20, cy - .128, top + .12), (cx + .20, cy - .108, top + .285), oak, 1, "x")
    for x, y in ((-.09, -.08), (.09, -.08), (-.09, .22), (.09, .22)):
        lathe("Foot", (cx + x, cy + y), [(.018, top), (.012, top + .02), (.016, top + .05)], brass, 14)
    light("LanternLeak", "POINT", (cx, cy + .09, top + .58), 12, (1, .60, .26), .03)
    # Radio-style hoofbeats
    tray = plain("Tray", (.22, .20, .18), .5, .6)
    tx, ty = 1.02, 1.55
    box("SoundCrate", (tx - .36, ty - .26, LOFT), (tx + .36, ty + .26, LOFT + .44), oak, 1.1)
    for a, b in (((-.28, -.20, 0), (.28, .20, .008)), ((-.28, -.20, 0), (-.272, .20, .055)), ((.272, -.20, 0), (.28, .20, .055)), ((-.28, -.20, 0), (.28, -.192, .055)), ((-.28, .192, 0), (.28, .20, .055))):
        box("Tray", (tx + a[0], ty + a[1], LOFT + .44 + a[2]), (tx + b[0], ty + b[1], LOFT + .44 + b[2]), tray, 1, bevel=.001)
    stone = plain("Gravel", (.105, .095, .082), .9)
    for _ in range(170):
        r = pick.uniform(.008, .017)
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=r, location=(tx + pick.uniform(-.25, .25), ty + pick.uniform(-.17, .17), LOFT + .452 + r * .5))
        bpy.context.active_object.data.materials.append(stone)
    husk, meat = plain("Coconut", (.115, .055, .024), .85), plain("CoconutMeat", (.72, .66, .54), .6)
    for x, y, lean in ((-.09, .02, .4), (.11, -.03, -.5)):
        cup = lathe("Coconut", (0, 0), [(.0, .066), (.032, .058), (.052, .038), (.062, .010), (.062, 0), (.052, 0), (.050, .012), (.040, .034), (.0, .052)], husk, 28)
        cup.location, cup.rotation_euler = (tx + x, ty + y, LOFT + .475), (lean, .25, 0)
    # Glowing paint, a brush, and a shoe on a stick
    glow = plain("GlowPaint", (.34, 1.0, .62), .4, emission=1.6)
    gx, gy = 1.75, 2.25
    lathe("PaintTin", (gx, gy), [(.0, LOFT), (.085, LOFT), (.085, LOFT + .17), (.078, LOFT + .17), (.078, LOFT + .14), (.0, LOFT + .14)], tray, 32)
    cylinder("Paint", (gx, gy, LOFT + .142), .077, .004, glow, segments=32)
    for _ in range(9):
        cylinder("Drip", (gx + pick.uniform(-.3, .25), gy + pick.uniform(-.25, .2), LOFT + .002), pick.uniform(.006, .022), .002, glow, segments=14)
    tube("Stick", [(gx + .22, gy - .25, LOFT + .05), (gx + .55, gy + .2, LOFT + .6), (gx + .85, gy + .62, LOFT + 1.15)], .016, oak, 4)
    horseshoe(gx + .20, gy - .27, LOFT + .035, flat=True, turn=30)
    light("PaintGlow", "POINT", (gx, gy, LOFT + .3), 5, (.34, 1.0, .62), .06)
    # The timetable, pinned to a post, and the gap between two walls
    box("CardPost", (-1.80, 1.86, LOFT), (-1.66, 2.0, 6.9), oak, 1.2)
    picture("Schedule", "schedule", (-1.73, 1.852, 4.98), .24, .284, 0).rotation_euler.z = math.radians(180)
    bpy.data.objects.remove(bpy.data.objects["Schedule"])
    card = picture("Schedule2", "schedule", (-1.652, 1.93, 4.98), .27, .32, 90)
    cylinder("CardPin", (-1.648, 1.93, 5.12), .007, .01, plain("ValveRed", (.45, .035, .025), .4), "x", 12)
    brown = kit.haven_material("weathered_planks", (.72, .50, .32), 1.0)
    y = .2
    while y < 5.6:
        if not 2.75 < y < 3.3:
            box("Kneewall", (-4.02, y, LOFT), (-3.98, y + .23, 5.75), brown, 1.7, "z", .003)
        y += .236
    box("GapDark", (-4.55, 2.4, LOFT), (-4.5, 3.8, 5.5), plain("Void", (.002, .002, .002), 1), 1, bevel=0)
    swung = box("SecretBoard", (-.02, 0, 0), (.02, .56, 2.38), brown, 1.7, "z", .003)
    swung.location, swung.rotation_euler.z = (-3.96, 2.78, LOFT), math.radians(-38)
    place("wooden_lantern_01", (2.55, 3.4, LOFT), 10)
    light("LoftLantern", "POINT", (2.5, 3.35, LOFT + .32), 70, (1, .62, .30), .05)
    light("LoftFill", "AREA", (.4, 4.9, 6.6), 170, (1, .76, .52), 1.4, target=(0, 1.4, 3.6))
    light("CardGlow", "SPOT", (-.7, 2.3, 5.9), 22, (1, .78, .5), .04, target=(-1.65, 1.93, 4.95)).data.spot_size = math.radians(40)
    light("GapGlow", "AREA", (-2.6, 3.5, 5.6), 34, (.6, .72, 1.0), .6, target=(-4, 3.0, 4.6))
    light("LanternRake", "AREA", (.7, 2.6, 5.7), 26, (1, .72, .44), .5, target=(-.62, 1.2, 4.1))
    place("old_military_crate", (-2.75, 4.7, LOFT), 74)
    place("wooden_bucket_02", (-3.3, 1.7, LOFT), 0)


def grounds():
    """The yard, the white wall, a fence, an orchard and the dark beyond."""
    grass, dirt = kit.haven_material("sparse_grass", (.58, .76, .42), .9), kit.haven_material("brown_mud_dry", (.72, .56, .42), 1.0)
    steps, size, verts, uvs = 90, 110, [], []
    for i in range(steps + 1):
        for j in range(steps + 1):
            x, y = (i / steps - .5) * size, (j / steps - .5) * size - 6
            r = math.hypot(x, y + 6)
            z = max(0, r - 24) ** 1.25 * .016 * (1 + .5 * math.sin(x * .11) * math.cos(y * .09))
            verts.append((x, y, z - (.09 if -5.4 < x < 5.4 and -.4 < y < 12.6 else .07)))
            uvs.append((x / 2.4, y / 2.4))
    mesh_object("Meadow", verts, [(i * (steps + 1) + j, (i + 1) * (steps + 1) + j, (i + 1) * (steps + 1) + j + 1, i * (steps + 1) + j + 1) for i in range(steps) for j in range(steps)], grass, True, uvs)
    rim = []
    for i in range(72):
        a = math.tau * i / 72
        r = 1 + .06 * math.sin(a * 5 + 1) + .04 * math.sin(a * 11)
        rim.append((8.6 * r * math.cos(a), -7.6 + 7.9 * r * math.sin(a), .0))
    rim.append((0, -7.6, 0))
    mesh_object("Yard", rim, [(i, (i + 1) % 72, 72) for i in range(72)], dirt, False, [(x / 2.6, y / 2.6) for x, y, _ in rim])
    box("Sill", (-1.45, -.35, 0), (1.45, .1, .035), kit.haven_material("wood_planks_dirt", (.7, .5, .36), 1.0), 1.4, "x")

    white = kit.haven_material("white_planks_clean", (.92, .90, .84), 1.0)
    roof = kit.haven_material("roof_slates_02", (.34, .30, .28), 1.0)
    box("WhiteWall", (-7.2, -21, -.1), (5.4, -17, 3.4), white, 2.0, "z", .01)
    mesh_object("MilkRoof", [(-7.7, -16.5, 3.25), (5.9, -16.5, 3.25), (5.9, -19, 5.0), (-7.7, -19, 5.0), (5.9, -21.5, 3.25), (-7.7, -21.5, 3.25)], [(0, 1, 2, 3), (3, 2, 4, 5)], roof, False, [(0, 0), (6, 0), (6, 1.6), (0, 1.6), (6, 3.2), (0, 3.2)])
    for x in (-7.2, 5.4):
        mesh_object("MilkGable", [(x, -17, 3.35), (x, -21, 3.35), (x, -19, 4.95)], [(0, 1, 2)], white, False, [(0, 0), (2, 0), (1, .8)])

    timber = kit.haven_material("weathered_planks", (.62, .54, .46), 1.0)
    def fence(a, b):
        a, b = Vector(a), Vector(b)
        count = max(1, round((b - a).length / 2.4))
        for i in range(count + 1):
            p = a.lerp(b, i / count)
            box("FencePost", (p.x - .06, p.y - .06, 0), (p.x + .06, p.y + .06, 1.25), timber, 1)
        for z in (.42, .78, 1.12):
            rail = box("FenceRail", (0, -.02, -.055), ((b - a).length, .02, .055), timber, 1.6, "x")
            rail.location, rail.rotation_euler.z = (a.x, a.y, z), math.atan2(b.y - a.y, b.x - a.x)
    fence((5.6, -1.0), (10.5, -4.0)); fence((10.5, -4.0), (11.5, -13.5)); fence((-6.0, -1.0), (-10.5, -4.5)); fence((-10.5, -8.5), (-9.5, -16)); fence((7.2, -17.5), (11.5, -13.5))
    # An old orchard to the west and a pond to the east
    bark, leaf = plain("Bark", (.055, .042, .032), .9), plain("Leaf", (.030, .055, .022), .8)
    for tx, ty in ((-14, -3), (-17, -7), (-14.5, -10.5), (-19, -2), (-19.5, -12), (-16, -15)):
        tube("AppleTrunk", [(tx, ty, 0), (tx + .1, ty, .8), (tx + .3, ty + .1, 1.6)], .16, bark, 4)
        verts, faces = [], []
        for _ in range(2600):
            a, b, r = pick.uniform(0, math.tau), math.acos(pick.uniform(-.7, 1)), 1.7 * pick.random() ** .3
            p = Vector((tx + .3 + r * math.sin(b) * math.cos(a) * 1.2, ty + .1 + r * math.sin(b) * math.sin(a) * 1.2, 2.7 + r * math.cos(b) * .8))
            u, v = Vector([pick.uniform(-1, 1) for _ in range(3)]).normalized() * .07, Vector([pick.uniform(-1, 1) for _ in range(3)]).normalized() * .05
            k = len(verts)
            verts += [tuple(p - u), tuple(p + v), tuple(p + u), tuple(p - v)]
            faces.append((k, k + 1, k + 2, k + 3))
        mesh_object("AppleCrown", verts, faces, leaf, False)
    pond = [(17 + 5.5 * math.cos(math.tau * i / 40), -9 + 3.8 * math.sin(math.tau * i / 40), .03) for i in range(40)]
    mesh_object("Pond", pond, [tuple(range(40))], plain("PondWater", (.01, .018, .024), .04), False)
    blade = plain("Blade", (.070, .105, .035), .7)
    tufts = []
    for kind in range(5):
        verts, faces = [], []
        for _ in range(46):
            a, r, lean = pick.uniform(0, math.tau), .15 * pick.random() ** .6, pick.uniform(.12, .62)
            x, y, tall, wide, face = r * math.cos(a), r * math.sin(a), pick.uniform(.14, .36), pick.uniform(.0025, .005), a + pick.uniform(-1, 1)
            base = len(verts)
            for s in range(4):
                q = s / 3
                qx, qy, w = x + math.cos(face) * lean * tall * q * q, y + math.sin(face) * lean * tall * q * q, wide * (1 - q * .92)
                verts += [(qx - math.sin(face) * w, qy + math.cos(face) * w, tall * q), (qx + math.sin(face) * w, qy - math.cos(face) * w, tall * q)]
            faces += [(base + 2 * s, base + 2 * s + 1, base + 2 * s + 3, base + 2 * s + 2) for s in range(3)]
        source = mesh_object(f"BarnTuft{kind}", verts, faces, blade)
        source.location.z = -40
        tufts.append(source.data)
    placed = 0
    while placed < 11000:
        a, r = pick.uniform(0, math.tau), 7.0 + 20 * pick.random() ** .8
        x, y = r * math.cos(a), r * math.sin(a) - 7.6
        if (x / 8.4) ** 2 + ((y + 7.6) / 7.7) ** 2 < 1 or -5.3 < x < 5.3 and -.2 < y < 12.4 or -7.4 < x < 5.6 and -21.2 < y < -16.9 or (x - 17) ** 2 / 30 + (y + 9) ** 2 / 14.5 < 1:
            continue
        clone = bpy.data.objects.new("Tuft", pick.choice(tufts))
        s = pick.uniform(.6, 1.3)
        clone.location, clone.rotation_euler, clone.scale = (x, y, -.06), (0, 0, pick.uniform(0, math.tau)), (s * 1.25, s * 1.25, s)
        bpy.context.collection.objects.link(clone)
        placed += 1
    trees = [conifer(f"BarnTree{i}", h, i + 20) for i, h in enumerate((10, 13, 16))]
    for tree in trees:
        tree.location.z = -60
    for i in range(150):
        a, r = pick.uniform(0, math.tau), pick.uniform(27, 46)
        if abs((a - PEAK + math.pi) % math.tau - math.pi) < math.radians(17):
            continue
        clone = bpy.data.objects.new("Spruce", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z, clone.scale = (r * math.cos(a), r * math.sin(a) - 6, max(0, r - 24) ** 1.25 * .014 - .2), pick.uniform(0, 6), [pick.uniform(.7, 1.25)] * 3
        bpy.context.collection.objects.link(clone)

    # The mountain, with the inn near its top
    verts = []
    for i in range(121):
        a = PEAK + math.radians(-48 + 96 * i / 120)
        verts += [(r * math.cos(a), r * math.sin(a) - 6, ridge(a, r)) for r in [50 + 6.5 * j for j in range(12)]]
    mesh_object("Mountain", verts, [(i * 12 + j, i * 12 + 12 + j, i * 12 + 13 + j, i * 12 + j + 1) for i in range(120) for j in range(11)], plain("MountainPine", (.007, .011, .011), .95))
    for i in range(1500):
        a, r = PEAK + math.radians(pick.uniform(-46, 46)), pick.uniform(54, 121)
        if abs(a - PEAK) < .035 and 98 < r < 110:
            continue
        clone = bpy.data.objects.new("Slope", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z, clone.scale = (r * math.cos(a), r * math.sin(a) - 6, ridge(a, r) - .5), pick.uniform(0, 6), [pick.uniform(.30, .52)] * 3
        bpy.context.collection.objects.link(clone)
    print("INN", [round(v, 1) for v in (107 * math.cos(PEAK), 107 * math.sin(PEAK) - 6, ridge(PEAK, 107) + 2)])

    # Four lines of tracks across the yard: a walk, a trot, a gallop, and a man with a stick
    mud = plain("PrintMud", (.026, .017, .010), .7)
    def line(y, prints):
        for x, dy in prints:
            horseshoe(x, y + dy, .006, .058, True, -90 + pick.uniform(-7, 7), mud, .010)
    line(-4.75, [(1.5 + i * .55, .11 if i % 2 else -.11) for i in range(11)])
    line(-5.35, [(1.4 + i * 1.25 + dx, dy) for i in range(5) for dx, dy in ((0, .1), (-.2, -.12), (.62, -.12), (.42, .1))])
    line(-5.95, [(1.3 + i * 2.3 + dx, dy) for i in range(3) for dx, dy in ((0, -.1), (.26, .1), (.60, -.09), (.90, .1))])
    for i in range(13):
        horseshoe(1.35 + i * .42, -6.5, .006, .058, True, -90, mud, .010)

    place("wine_barrel_01", (-4.55, -.75, 0), 10)
    phones.hooded_phone((3.95, -.04, 0))
    place("Rockingchair_01", (3.05, -1.15, 0), 200)
    place("wooden_picnic_table", (-6.2, -5.6, 0), 24)
    place("vintage_oil_lamp", (-6.2, -5.6, .78), 0)
    light("PicnicLamp", "POINT", (-6.2, -5.6, 1.05), 7, (1, .60, .28), .04)
    place("wooden_bucket_01", (2.4, -.7, 0), 0)
    place("rusted_spade_01", (4.6, -.35, 0), 0)
    place("wooden_axe", (-5.6, -1.6, 0), 30)
    # Lamps
    black = plain("Iron", (.05, .048, .045), .5, .8)
    for x in (-2.35, 2.35):
        tube("Gooseneck", [(x, -.05, 3.35), (x, -.35, 3.75), (x, -.62, 3.72), (x, -.72, 3.55)], .018, black, 4)
        lathe("BarnShade", (x, -.72), [(.03, 3.56), (.06, 3.52), (.19, 3.40), (.20, 3.385)], plain("ShadeGreen", (.03, .10, .07), .35), 32)
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.045, location=(x, -.72, 3.42))
        bpy.context.active_object.data.materials.append(plain("WarmBulb", (1, .66, .34), .3, emission=22))
        light("BarnLamp", "SPOT", (x, -.72, 3.33), 420, (1, .70, .40), .06, target=(x * .9, -1.6, 0)).data.spot_size = math.radians(140)
    bulbs(sagging((-4.6, -.2, 4.3), (-7.5, -7.5, 3.4), .5), 5)
    bulbs(sagging((4.6, -.2, 4.3), (8.2, -7.5, 3.4), .5), 5)
    for x in (-7.5, 8.2):
        box("StringPole", (x - .05, -7.55, 0), (x + .05, -7.45, 3.5), timber, 1)
    light("YardWarm", "AREA", (1.4, -8.6, 4.8), 170, (1, .72, .46), 1.8, target=(1.3, -7.9, 0))
    light("WallWash", "AREA", (-1, -10.5, 5.2), 260, (.60, .74, 1.0), 2.5, target=(-1, -17, 1.6))
    kit.sky("rogland_moonlit_night", .42, 60, (.66, .80, 1.18))
    light("Moon", "SUN", (0, 0, 20), 1.0, (.60, .74, 1.0), .009, target=(-9, 5, 0))


def taken():
    """What is left where Ned stood: his flashlight, and two sets of footprints to the wall."""
    x, y = -1.45, -5.25
    for side, up, size in ((0, 0, .75), (2.1, .3, .4), (-2.4, -.2, .4)):
        at = (107 * math.cos(PEAK) - side * math.sin(PEAK), 107 * math.sin(PEAK) - 6 + side * math.cos(PEAK), ridge(PEAK, 107) + 2 + up)
        bpy.ops.mesh.primitive_uv_sphere_add(radius=size, location=at)
        bpy.context.active_object.data.materials.append(plain("InnWindow", (1, .70, .34), .3, emission=30))
    place("vintage_flashlight", (x, y, .035), 165)
    light("Fallen", "SPOT", (x + .06, y + .1, .06), 60, (1, .86, .62), .02, target=(x - 1.4, y + 3.6, .2)).data.spot_size = math.radians(34)
    mud = plain("PrintMud", (.026, .017, .010), .7)
    for side, sway in ((-.22, .0), (.22, .35)):
        for i in range(14):
            t = (i + sway) / 14
            px, py = x + side + (-3.35 - x) * t + (.07 if i % 2 else -.07), y + (-.35 - y) * t
            for dy, r, l in ((0, .052, 1.6), (-.15, .042, 1.05)):
                sole = cylinder("Sole", (px, py + dy, .004), r, .006, plain("SolePrint", (.012, .008, .005), .8), segments=20)
                sole.scale.y = l


def cellar():
    stone = kit.haven_material("old_stone_wall", (.66, .58, .50), 1.0)
    ground, oak = kit.haven_material("dirt_floor", (.60, .50, .40), 1.0), kit.haven_material("wood_table_001", (.52, .34, .20), 1.0)
    brown, iron = kit.haven_material("weathered_planks", (.66, .48, .32), 1.0), plain("OldIron", (.10, .085, .075), .5, .8)
    brass, rope, dark = plain("Brass", (.72, .48, .18), .28, 1), plain("Rope", (.36, .26, .14), .9), plain("Void", (.002, .002, .002), 1)
    h = 2.35
    box("CellarFloor", (-2.6, -6, -.06), (2.6, 4.2, 0), ground, 2.0, "y", 0)
    kit.wall("CellarN", "y", 2.6, (-2.4, 2.4), h, .3, stone, ((-.8, .8, 0, 2.05),), tile=1.8)
    kit.wall("CellarS", "y", -2.6, (-2.4, 2.4), h, .3, stone, ((-.75, .75, 0, 1.95),), tile=1.8)
    for x in (-2.4, 2.4):
        kit.wall(f"CellarSide{x}", "x", x, (-2.7, 2.7), h, .3, stone, tile=1.8)
    box("CellarCeiling", (-2.6, -2.8, h), (2.6, 2.8, h + .05), brown, 1.6, "x", 0)
    for y in (-1.9, -.75, .55, 1.75):
        box("CellarBeam", (-2.4, y - .09, h - .2), (2.4, y + .09, h), oak, 1.4, "x")
    # The grain lift: a slatted gate in front of a shaft
    for x in (-.88, .80):
        box("LiftJamb", (x, 2.36, 0), (x + .08, 2.5, 2.12), oak, 1.2)
    box("LiftHead", (-.9, 2.36, 2.05), (.9, 2.5, 2.2), oak, 1.2, "x")
    for i in range(8):
        box("GateSlat", (-.79 + i * .2, 2.41, .04), (-.65 + i * .2, 2.44, 1.98), brown, 1.4, "z")
    for z in (.18, 1.0, 1.75):
        box("GateRail", (-.79, 2.385, z), (.79, 2.41, z + .13), oak, 1.4, "x")
    kit.wall("ShaftN", "y", 4.0, (-.95, .95), 5, .1, brown, tile=1.6)
    for x in (-.95, .95):
        kit.wall(f"Shaft{x}", "x", x, (2.7, 4.0), 5, .1, brown, tile=1.6)
    box("LiftPlatform", (-.85, 2.8, .05), (.85, 3.95, .12), oak, 1.2)
    light("ShaftLight", "AREA", (0, 3.4, 4.6), 26, (.62, .74, 1.0), .8, target=(0, 3.3, 0))
    # Pulley, rope and the empty hook
    wheel = lathe("Pulley", (0, 0), [(.02, -.025), (.12, -.025), (.10, 0), (.12, .025), (.02, .025)], iron, 36)
    wheel.location, wheel.rotation_euler = (1.25, 2.30, 2.12), (math.pi / 2, 0, 0)
    tube("LiftRope", [(.55, 2.33, 2.0), (.8, 2.32, 2.2), (1.25, 2.30, 2.245), (1.355, 2.30, 2.12), (1.36, 2.30, 1.9), (1.36, 2.30, 1.42)], .013, rope, 4)
    tube("Hook", [(1.36, 2.30, 1.44), (1.36, 2.30, 1.36), (1.40, 2.30, 1.29), (1.36, 2.30, 1.24), (1.31, 2.30, 1.27), (1.315, 2.30, 1.31)], .011, iron, 4)
    picture("LiftTag", "lift", (1.72, 2.435, 1.55), .42, .266, 0)
    # A rain barrel with a tap, and two jugs of the wrong size
    place("wine_barrel_01", (1.85, .95, 0), 0, 1.0)
    cylinder("Tap", (1.48, .95, .42), .014, .16, brass, "x", 14)
    tube("Spout", [(1.40, .95, .42), (1.385, .95, .40), (1.383, .95, .36)], .012, brass, 4)
    place("wooden_bucket_01", (1.02, 1.45, 0), 10, 1.15)
    place("wooden_bucket_02", (1.38, 1.62, 0), 60, .85)
    # Somebody has been kind
    place("vintage_day_bed", (-1.75, .15, 0), 90, .95)
    blanket = kit.haven_material("fabric_pattern_05", (.30, .10, .08), 1.0)
    steps, verts, uvs = 22, [], []
    for i in range(steps + 1):
        for j in range(steps + 1):
            u, v = i / steps, j / steps
            x, y = -2.12 + .92 * u, -.65 + 1.45 * v
            edge = max(0, u - .80) / .20
            verts.append((x - edge * .10, y, .60 + .035 * math.sin(u * 9 + v * 5) + .03 * math.sin(v * 13 + u * 4) - edge ** 1.4 * .30))
            uvs.append((u * 1.0, v * 1.6))
    mesh_object("Blanket", verts, [(i * (steps + 1) + j, (i + 1) * (steps + 1) + j, (i + 1) * (steps + 1) + j + 1, i * (steps + 1) + j + 1) for i in range(steps) for j in range(steps)], blanket, True, uvs, .012)
    place("wooden_crate_01", (-1.25, 1.75, 0), 8, 1.0)
    place("side_table_01", (-1.55, 1.55, 0), 0, 1.0)
    bpy.context.view_layer.update()
    top = max((o.matrix_world @ Vector(c)).z for o in bpy.data.objects if "side_table" in o.name.lower() and o.type == "MESH" and not o.hide_render for c in o.bound_box)
    print("SUPPER", round(top, 3))
    china, bread = plain("China", (.74, .72, .66), .25), plain("Bread", (.62, .44, .22), .8)
    sx, sy = -1.55, 1.55
    lathe("Plate", (sx, sy), [(.0, top + .004), (.07, top + .004), (.115, top + .016), (.118, top + .018), (.07, top + .009), (.0, top + .009)], china, 48)
    for k in range(2):
        for z, material in ((.010, bread), (.024, plain("Filling", (.40, .46, .14), .7)), (.030, bread)):
            half = mesh_object("Sandwich", [(-.055, -.028, 0), (.055, -.028, 0), (.0, .030, 0), (-.055, -.028, .013), (.055, -.028, .013), (.0, .030, .013)], [(0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)], material, False)
            half.location, half.rotation_euler.z = (sx - .015 + k * .02, sy + (-.03 if k else .036), top + z), math.radians(180 * k + 20)
    cylinder("Mint", (sx + .085, sy - .03, top + .02), .011, .007, plain("Peppermint", (.86, .80, .76), .25), segments=20)
    # The way below: an iron grille over a tunnel that keeps going
    kit.wall("TunnelW", "x", -.85, (-12, -2.7), 2.0, .2, stone, tile=1.8)
    kit.wall("TunnelE", "x", .85, (-12, -2.7), 2.0, .2, stone, tile=1.8)
    box("TunnelRoof", (-1, -12, 1.97), (1, -2.7, 2.05), stone, 1.8, "y", 0)
    box("TunnelFloor", (-1, -12, -.05), (1, -5.9, 0), ground, 2, "y", 0)
    box("TunnelEnd", (-1, -12.1, 0), (1, -12, 2), dark, 1, bevel=0)
    for i in range(9):
        cylinder("GrilleBar", (-.70 + i * .175, -2.52, .98), .013, 1.94, iron, segments=12)
    for z in (.25, 1.0, 1.7):
        box("GrilleRail", (-.75, -2.535, z), (.75, -2.505, z + .04), iron, 1)
    box("Padlock", (.52, -2.50, .92), (.62, -2.46, 1.05), brass, 1, bevel=.008)
    for y in (-5.5, -8.5):
        tube("TunnelCord", [(.6, y, 1.97), (.6, y, 1.8)], .006, iron, 3)
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.03, location=(.6, y, 1.77))
        bpy.context.active_object.data.materials.append(plain("WarmBulb", (1, .66, .34), .3, emission=22))
        light("TunnelBulb", "POINT", (.55, y, 1.72), 9, (1, .62, .30), .03)
    picture("Scrap", "scrap", (-.42, -2.06, .006), .34, .262, 192, True)
    place("wooden_lantern_01", (.62, -1.75, 0), 20)
    light("CellarLantern", "POINT", (.60, -1.72, .34), 26, (1, .58, .26), .05)
    place("Lantern_01", (.35, .55, h - .62), 0, 1.0)
    tube("LanternCord", [(.35, .55, h - .3), (.35, .55, h)], .006, iron, 3)
    light("HangingLantern", "POINT", (.35, .50, h - .50), 125, (1, .66, .36), .05)
    light("LiftFill", "AREA", (.2, .2, 2.0), 26, (1, .74, .50), .7, target=(.6, 2.6, 1.1))
    light("BedFill", "AREA", (-.5, -.6, 2.0), 16, (.70, .78, 1.0), .8, target=(-2, .4, .6))
    kit.sky("rogland_moonlit_night", .02)


PAPERS = {"guestbook": (("guestbook", 0, 0, .62, .42, 0),), "schedule": (("schedule", 0, 0, .24, .284, 2),), "scrap": (("scrap", 0, 0, .34, .262, -4),), "lift": (("lift", 0, 0, .30, .19, 0),), "glass": (("glass", 0, 0, .24, .18, 0),)}


def papers(names):
    wood = kit.haven_material("wood_table_001", (.62, .40, .24), .9)
    box("Desk", (-1.4, -1, -.05), (1.4, 1, 0), wood, 1.2, "x", 0)
    light("Lamp", "AREA", (-.42, .55, .75), 8, (1, .78, .50), .22, target=(0, 0, 0))
    light("Fill", "AREA", (.6, -.5, .9), 2.6, (.66, .74, 1.0), .8, target=(0, 0, 0))
    kit.sky("lake_pier", .04)
    kit.cycles(128)
    target = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms")
    for name in names or PAPERS:
        sheets = [picture(f"Page{i}", page, (x, y, .0012), w, h, turn, True) for i, (page, x, y, w, h, turn) in enumerate(PAPERS[name])]
        _, _, _, w, h, _ = PAPERS[name][0]
        need = max(w * 1.12, h * 1.12 * 1.6)
        kit.camera((0, -need * .12, need * .95), (0, 0, 0), 36 * .95)
        kit.render(os.path.join(target, f"close_{name}.png"), 1920, 1200)
        for sheet in sheets:
            sheet.hide_render = True


def horse():
    """A side view of a horse on a clear background, for the lantern slide."""
    kit.reset()
    parts = [o for o in place("horse_statue_01", (0, 0, 0)) if not o.hide_render]
    bpy.context.view_layer.update()
    corners = [o.matrix_world @ Vector(c) for o in parts for c in o.bound_box]
    low, high = [min(c[i] for c in corners) for i in range(3)], [max(c[i] for c in corners) for i in range(3)]
    print("HORSE", [round(v, 3) for v in low + high])
    centre, size = [(a + b) / 2 for a, b in zip(low, high)], [b - a for a, b in zip(low, high)]
    along = 0 if size[0] > size[1] else 1
    eye = list(centre)
    eye[1 - along] -= 5
    camera = kit.camera(eye, centre)
    camera.data.type, camera.data.ortho_scale = "ORTHO", max(size) * 1.1
    light("Side", "SUN", (0, 0, 5), 3, (1, 1, 1), .1, target=(centre[0] + (2 if along == 0 else 4), centre[1] + 4, centre[2] - 1))
    kit.sky("lake_pier", .6)
    kit.cycles(48)
    bpy.context.scene.render.film_transparent = True
    kit.render(os.path.join(PAGES, "horse_shape.png"), 1400, 1400)


def main():
    tent.phones = phones
    args = sys.argv[sys.argv.index("--") + 1:]
    mode, wanted = args[0], args[1:]
    if mode == "horse":
        horse()
        return
    if mode == "papers":
        kit.reset()
        papers(wanted)
        print("ROOM_OK", mode)
        return
    yard, inside, loft_eye = BARN["yard"], BARN["floor"], BARN["loft"]
    looks = {"barn": {"yard_n": (yard, (.4, 0, 2.6)), "yard_e": (yard, (4.6, -5.2, .6)), "yard_s": (yard, (-1, -17, 1.8)), "floor_n": (inside, (.2, 12, 1.4)), "floor_e": (inside, (3.4, 8.4, .9)), "floor_w": (inside, (-5, 7.6, 1.5)),
                      "floor_s": (inside, (-.8, 0, 2.6)), "loft_s": (loft_eye, (.1, 0, 4.3)), "loft_w": (loft_eye, (-4, 2.4, 4.6)), "loft_e": (loft_eye, (3.6, 1.6, 4.0))},
             "after": {"yard2_n": (AFTER["yard2"], (-1.8, -2, .6)), "yard2_m": (AFTER["yard2"], (95, -56, 40))}, "cellar": {"cellar_n": (CELLAR["cellar"], (.4, 2.6, 1.2)), "cellar_w": (CELLAR["cellar"], (-2.4, .8, .8)), "cellar_s": (CELLAR["cellar"], (0, -2.6, .9))}}
    for name, places in (("barn", BARN), ("after", AFTER), ("cellar", CELLAR)):
        places = {k: v for k, v in places.items() if not wanted or k in wanted or name in wanted or any(w.startswith(k + "_") for w in wanted)}
        if not places:
            continue
        kit.reset()
        pick.seed(46)
        if name == "cellar":
            cellar()
        else:
            shell(); floor(); loft(); grounds()
            if name == "after":
                taken()
        finish_lights()
        if mode == "phones":
            phones.close_up("phone_barn", (3.80, -1.02, 1.52), (3.97, 0, 1.44), 32)
        elif mode == "preview":
            kit.cycles(40)
            for shot, (eye, look) in looks[name].items():
                if any("_" in w for w in wanted) and shot not in wanted:
                    continue
                kit.camera(eye, look, 19)
                kit.render(os.path.join(kit.WORK, "previews", f"barn_{shot}.png"), 960, 540)
        else:
            final = mode == "pano"
            kit.cycles(80 if final else 32)
            for key, eye in places.items():
                kit.camera(eye, panorama=True)
                kit.render(os.path.join(kit.WORK, "final" if final else "draft", f"barn_{key}.png"), 8192 if final else 2048, 4096 if final else 1024)
    print("ROOM_OK", mode)


if __name__ == "__main__":
    main()
