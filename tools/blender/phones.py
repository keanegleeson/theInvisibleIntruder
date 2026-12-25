"""The telephones Nancy calls home from: a rotary desk set, a wall coin telephone, a hood for it and a lighted booth.

Everything is built facing south (-Y) at the origin, then moved into place.
blender -b --python tools/blender/phones.py -- preview
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
from kit import box, cylinder, light, plain, text
from mathutils import Matrix, Vector
from room_tent import lathe, mesh_object, tube


def bakelite():
    return plain("Bakelite", (.012, .012, .013), .16)


def moved(build):
    """Runs a builder at the origin, then moves everything it made."""
    def wrapped(location, turn=0.0, **options):
        before = set(bpy.data.objects)
        build(**options)
        bpy.context.view_layer.update()
        matrix = Matrix.Translation(location) @ Matrix.Rotation(math.radians(turn), 4, "Z")
        made = [o for o in bpy.data.objects if o not in before]
        for obj in made:
            if obj.parent is None:
                obj.matrix_world = matrix @ obj.matrix_world
        return made
    return wrapped


def loft(name, rings, material, segments=48, power=3.6):
    """A rounded body from (height, half width, half depth, centre y) rings."""
    verts, faces = [], []
    for z, w, d, y in rings:
        for i in range(segments):
            a = math.tau * i / segments
            c, s = math.cos(a), math.sin(a)
            verts.append((w * math.copysign(abs(c) ** (2 / power), c), y + d * math.copysign(abs(s) ** (2 / power), s), z))
    for r in range(len(rings) - 1):
        for i in range(segments):
            j = (i + 1) % segments
            faces.append((r * segments + i, r * segments + j, (r + 1) * segments + j, (r + 1) * segments + i))
    faces += [tuple(range(segments))[::-1], tuple(range((len(rings) - 1) * segments, len(rings) * segments))]
    return mesh_object(name, verts, faces, material)


def dial(matrix, size=1.0):
    """A rotary dial facing +Z before the matrix is applied."""
    cream, black, steel = plain("DialPlate", (.74, .70, .60), .35), bakelite(), plain("DialSteel", (.62, .60, .56), .22, 1)
    before = set(bpy.data.objects)
    cylinder("DialRim", (0, 0, .001), .047 * size, .004, black, segments=64)
    cylinder("DialPlate", (0, 0, .003), .044 * size, .002, cream, segments=64)
    cylinder("DialWheel", (0, 0, .0065), .036 * size, .0022, steel, segments=64)
    for i in range(10):
        a = math.radians(62 + i * 29)
        cylinder("DialHole", (.0272 * size * math.cos(a), .0272 * size * math.sin(a), .0078), .0052 * size, .0006, cream, segments=20)
        digit = text(str((i + 1) % 10), (.0402 * size * math.cos(a), .0402 * size * math.sin(a), .0043), .0072 * size, black, extrude=.0001)
        digit.rotation_euler = (0, 0, 0)
    cylinder("DialCap", (0, 0, .008), .0145 * size, .002, cream, segments=40)
    stop = box("DialStop", (-.002, -.006, .008), (.002, .006, .0105), steel, 1, bevel=.0005)
    stop.location, stop.rotation_euler.z = (.034 * size * math.cos(math.radians(-32)), .034 * size * math.sin(math.radians(-32)), 0), math.radians(58)
    bpy.context.view_layer.update()
    for obj in set(bpy.data.objects) - before:
        obj.matrix_world = matrix @ obj.matrix_world


def handset(matrix, long=.205):
    before = set(bpy.data.objects)
    black, h = bakelite(), long / 2
    tube("Grip", [(-h, 0, -.006), (-h * .82, 0, .016), (-h * .4, 0, .026), (0, 0, .028), (h * .4, 0, .026), (h * .82, 0, .016), (h, 0, -.006)], .0135, black, 8)
    for side in (-1, 1):
        lathe("Cup", (side * h * .95, 0), [(.0, -.034), (.022, -.034), (.028, -.030), (.029, -.018), (.021, -.006), (.014, .008), (.0, .012)], black, 40)
    bpy.context.view_layer.update()
    for obj in set(bpy.data.objects) - before:
        obj.matrix_world = matrix @ obj.matrix_world


def coil(name, a, b, drop, turns=34, radius=.0065):
    a, b, points = Vector(a), Vector(b), []
    for i in range(turns * 6 + 1):
        t = i / (turns * 6)
        p = a.lerp(b, t) - Vector((0, 0, drop * math.sin(math.pi * t)))
        w = math.tau * turns * t
        points.append((p.x + radius * math.cos(w), p.y + radius * math.sin(w), p.z + radius * .4 * math.sin(w)))
    return tube(name, points, .0017, bakelite(), 3)


@moved
def desk_phone():
    loft("PhoneBody", [(.0, .098, .108, 0), (.006, .104, .114, 0), (.028, .103, .112, .001), (.050, .098, .096, .014), (.074, .090, .073, .032), (.098, .082, .050, .049), (.110, .074, .040, .054), (.114, .062, .030, .055)], bakelite())
    dial(Matrix.Translation((0, -.052, .064)) @ Matrix.Rotation(math.radians(37), 4, "X"))
    for x in (-.052, .052):
        for y in (.030, .078):
            box("Cradle", (x - .012, y - .006, .108), (x + .012, y + .006, .142), bakelite(), 1, bevel=.004)
    handset(Matrix.Translation((0, .054, .148)))
    coil("PhoneCord", (-.10, .05, .118), (-.10, .075, .02), -.03, 22)


@moved
def wall_phone():
    """A black coin telephone about half a metre tall, its back on the plane y = 0."""
    black, steel = bakelite(), plain("CoinSteel", (.60, .59, .56), .26, 1)
    box("CoinBox", (-.095, -.15, 0), (.095, 0, .24), black, 1, bevel=.012)
    box("CoinHead", (-.088, -.125, .235), (.088, 0, .46), black, 1, bevel=.022)
    dial(Matrix.Translation((0, -.1275, .335)) @ Matrix.Rotation(math.radians(90), 4, "X"), 1.25)
    for x, r in ((-.048, .013), (0, .0105), (.048, .0145)):
        cylinder("CoinRing", (x, -.062, .468), r + .005, .012, steel, segments=30)
        cylinder("CoinSlot", (x, -.062, .4745), r * .8, .001, plain("Void", (.002, .002, .002), 1), segments=24)
    box("CoinPlate", (-.07, -.1535, .13), (.07, -.149, .205), steel, 1, bevel=.002)
    ink = plain("CoinInk", (.03, .03, .03), .6)
    text("LOCAL CALLS", (0, -.1545, .182), .014, ink)
    text("10 CENTS", (0, -.1545, .152), .020, ink)
    box("CoinReturn", (-.03, -.1535, .035), (.03, -.149, .085), plain("Void", (.002, .002, .002), 1), 1, bevel=.002)
    box("Hook", (-.150, -.075, .345), (-.085, -.055, .362), steel, 1, bevel=.003)
    handset(Matrix.Translation((-.142, -.075, .285)) @ Matrix.Rotation(math.radians(90), 4, "Y") @ Matrix.Rotation(math.radians(180), 4, "X"))
    coil("PhoneCord", (-.135, -.075, .175), (-.06, -.12, .02), .16, 40)


@moved
def hooded_phone(wood=None, sign="GUEST TELEPHONE"):
    """A wall telephone with a backboard, side boards and a small pitched roof. The floor is z = 0."""
    wood = wood or kit.haven_material("weathered_planks", (.66, .50, .34), 1.0)
    white = kit.haven_material("white_planks_clean", (.86, .82, .74), 1.0)
    box("PhoneBack", (-.34, -.03, .95), (.34, 0, 2.02), wood, 1.2, "z")
    for x in (-.36, .34):
        box("PhoneSide", (x, -.30, 1.05), (x + .025, 0, 1.98), wood, 1.2, "z")
    box("PhoneShelf", (-.34, -.28, 1.05), (.34, -.03, 1.08), wood, 1.2, "x")
    shingle = kit.haven_material("roof_slates_02", (.34, .30, .28), 1.0)
    mesh_object("PhoneRoof", [(-.44, -.40, 1.95), (.44, -.40, 1.95), (.44, .0, 2.20), (-.44, .0, 2.20)], [(0, 1, 2, 3)], shingle, False, [(0, 0), (.6, 0), (.6, .35), (0, .35)], .03)
    box("PhoneSign", (-.31, -.345, 1.86), (.31, -.325, 1.97), white, 1.2, "x")
    text(sign, (0, -.362, 1.915), .058, plain("SignRed", (.24, .02, .015), .6))
    wall_phone((0.03, -.032, 1.17))
    book = plain("PhoneBook", (.30, .20, .05), .8)
    box("PhoneBook", (.13, -.25, 1.082), (.32, -.06, 1.115), book, 1, bevel=.003)
    glow = plain("PhoneBulb", (1, .74, .44), .3, emission=14)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=.025, location=(.16, -.24, 1.93))
    bpy.context.active_object.data.materials.append(glow)
    light("PhoneLamp", "POINT", (.12, -.27, 1.88), 9, (1, .74, .46), .03)


@moved
def booth():
    """A wood and glass telephone booth with a lighted sign, open at the front."""
    red = kit.haven_material("wood_peeling_paint_weathered", (.42, .06, .045), 1.0)
    glass = plain("BoothGlass", (.92, .96, .95), .03, transmission=1.0)
    w, h = .46, 2.18
    box("BoothFloor", (-w, -w, 0), (w, w, .07), red, 1.2, "x")
    for x in (-w, w - .07):
        for y in (-w, w - .07):
            box("BoothPost", (x, y, .07), (x + .07, y + .07, h), red, 1.2, "z")
    box("BoothRoof", (-w - .05, -w - .05, h), (w + .05, w + .05, h + .09), red, 1.2, "x", .015)
    box("BoothCrown", (-w + .04, -w + .04, h + .09), (w - .04, w - .04, h + .15), red, 1.2, "x", .02)
    box("BoothBack", (-w + .07, w - .05, .07), (w - .07, w - .02, h), kit.haven_material("wood_table_001", (.62, .40, .24), .9), 1.2, "z")
    for x in (-w + .02, w - .05):
        box("BoothPanel", (x, -w + .07, .07), (x + .03, w - .07, .85), red, 1.2, "z")
        for z in (.85, 1.46, h - .20):
            box("BoothBar", (x - .005, -w + .07, z), (x + .035, w - .07, z + .045), red, 1.2, "y")
        box("BoothPane", (x + .012, -w + .07, .89), (x + .018, w - .07, h - .20), glass, 1, bevel=0)
    box("BoothSign", (-w + .05, -w - .012, h - .21), (w - .05, -w + .02, h - .03), plain("BoothGlow", (1, .84, .58), .4, emission=2.6), 1, bevel=.004)
    text("TELEPHONE", (0, -w - .016, h - .12), .115, plain("SignRed", (.24, .02, .015), .6))
    box("BoothShelf", (-w + .07, w - .24, .98), (w - .07, w - .05, 1.01), plain("CoinSteel", (.60, .59, .56), .26, 1), 1, "x")
    wall_phone((.05, w - .052, 1.13))
    box("PhoneBook", (.17, w - .23, 1.012), (.36, w - .07, 1.05), plain("PhoneBook", (.30, .20, .05), .8), 1, bevel=.003)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=.045, location=(0, 0, h - .05))
    bpy.context.active_object.data.materials.append(plain("BoothBulb", (1, .82, .56), .3, emission=14))
    light("BoothLamp", "POINT", (0, -.05, h - .13), 26, (1, .80, .54), .05)


def close_up(name, eye, look, lens, samples=128):
    """A picture of a telephone where it really stands, shown while Nancy is on the line."""
    kit.cycles(samples)
    kit.camera(eye, look, lens)
    kit.render(os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms", f"close_{name}.png"), 1920, 1200)


if __name__ == "__main__":
    kit.reset()
    kit.sky("lake_pier", .5)
    box("Ground", (-4, -4, -.05), (6, 4, 0), plain("Ground", (.12, .11, .10), .8), 1)
    booth((0, 0, 0))
    box("Wall", (1.0, .46, 0), (3, .5, 3), plain("Wall", (.25, .07, .05), .8), 1)
    hooded_phone((1.7, .46, 0))
    box("Table", (2.6, -.4, .7), (3.6, .4, .75), plain("Table", (.20, .10, .05), .4), 1)
    desk_phone((3.0, 0, .75), 20)
    kit.cycles(40)
    for name, eye, look, lens in (("booth", (-.6, -4.2, 1.5), (.1, 0, 1.15), 40), ("hood", (1.5, -1.0, 1.5), (1.7, .4, 1.45), 32), ("desk", (2.85, -.55, 1.15), (3.0, 0, .80), 45)):
        kit.camera(eye, look, lens)
        kit.render(os.path.join(kit.WORK, "previews", f"phone_{name}.png"), 800, 600)
    print("ROOM_OK phones")
