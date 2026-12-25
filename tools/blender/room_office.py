"""Pine Grove Camp office at dusk.

blender -b --python tools/blender/room_office.py -- preview | pano
North (+Y) is the counter, west (-X) the lake windows, east (+X) the stove corner, south (-Y) the door.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
from kit import box, cylinder, light, place, plain, text, wall, window

VIEWPOINTS = {"door": (0.2, -2.0, 1.55), "counter": (0.0, 0.35, 1.55), "stove": (2.0, -0.9, 1.5), "shelf": (1.62, -2.1, 1.5)}
W, D, H = 3.6, 3.1, 2.9


def shell():
    planks = kit.haven_material("brown_planks_03", (1.0, 0.74, 0.50), 1.5)
    floor = kit.haven_material("old_wood_floor", (1.0, 0.80, 0.60), 1.35)
    trim = kit.haven_material("wood_table_001", (0.80, 0.54, 0.36), 1.25)
    roof = kit.haven_material("dark_wooden_planks", (1.0, 0.80, 0.60), 1.6)

    box("Floor", (-W, -D, -0.1), (W, D, 0), floor, 2.0, "y", 0)
    box("Ceiling", (-W, -D, H), (W, D, H + 0.08), roof, 2.2, "x", 0)
    wall("West", "x", -W, (-D, D), H, 0.16, planks, [(-1.9, -0.15, 0.95, 2.25), (0.45, 2.2, 0.95, 2.25)])
    wall("East", "x", W, (-D, D), H, 0.16, planks)
    wall("North", "y", D, (-W, W), H, 0.16, planks, [(2.0, 2.85, 0, 2.08)])
    wall("South", "y", -D, (-W, W), H, 0.16, planks, [(-0.45, 0.5, 0, 2.1), (1.3, 2.7, 1.0, 2.2)])

    window("LakeA", "x", -W, -1.9, -0.15, 0.95, 2.25, trim)
    window("LakeB", "x", -W, 0.45, 2.2, 0.95, 2.25, trim)
    window("Porch", "y", -D, 1.3, 2.7, 1.0, 2.2, trim)
    for y in (-2.2, -0.75, 0.7, 2.15):
        box(f"Beam{y}", (-W, y - 0.09, H - 0.24), (W, y + 0.09, H), trim, 1.6)
    box("Ridge", (-0.11, -D, H - 0.36), (0.11, D, H - 0.2), trim, 1.6)
    for x in (-W + 0.13, W - 0.13):
        for y in (-D + 0.13, D - 0.13):
            box(f"Post{x}{y}", (x - 0.08, y - 0.08, 0), (x + 0.08, y + 0.08, H), trim, 1.6)
    for name, low, high in (
        ("SkirtN", (-W + .08, D - .11, 0), (2.0, D - .08, .15)), ("SkirtE", (W - .11, -D + .08, 0), (W - .08, D - .08, .15)),
        ("SkirtW", (-W + .08, -D + .08, 0), (-W + .11, D - .08, .15)), ("SkirtS", (.6, -D + .08, 0), (W - .08, -D + .11, .15))):
        box(name, low, high, trim, 1.4)

    def door(name, x0, x1, y, head, room_side):
        depth = 0.1 * room_side
        for a, b in ((x0 - .1, x0), (x1, x1 + .1)):
            box(f"{name}Jamb{a}", (a, min(y, y + depth), 0), (b, max(y, y + depth), head + .1), trim, 1.4)
        box(f"{name}Head", (x0 - .1, min(y, y + depth), head), (x1 + .1, max(y, y + depth), head + .1), trim, 1.4)
        leaf = kit.haven_material("wood_cabinet_worn_long", (0.50, 0.68, 0.58), 1.3)
        box(f"{name}Leaf", (x0, y - .025, .01), (x1, y + .025, head), leaf, 1.6, "z")
        for z0, z1 in ((.18, .92), (1.08, head - .16)):
            front = y + .035 * room_side
            box(f"{name}Panel{z0}", (x0 + .14, min(y, front), z0), (x1 - .14, max(y, front), z1), leaf, 1.2, "z", .012)
        brass = plain("Brass", (0.72, 0.48, 0.18), 0.28, 1.0)
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.032, location=(x0 + .08, y + .075 * room_side, 1.0))
        bpy.context.active_object.data.materials.append(brass)
        bpy.ops.object.shade_smooth()

    door("PorchDoor", -0.45, 0.5, -D, 2.1, 1)
    door("PantryDoor", 2.0, 2.85, D, 2.08, -1)


def counter():
    front = kit.haven_material("wood_cabinet_worn_long", (0.95, 0.62, 0.38), 1.3)
    top = kit.haven_material("wood_table_001", (0.80, 0.50, 0.30), 0.85)
    box("CounterBody", (-1.65, 1.28, .08), (1.35, 1.82, 1.0), front, 1.5, "z")
    box("CounterKick", (-1.6, 1.33, 0), (1.3, 1.8, .1), plain("Kick", (.02, .015, .01), .8))
    box("CounterTop", (-1.75, 1.18, 1.0), (1.45, 1.92, 1.055), top, 1.4, "x", .012)
    for i in range(5):
        x = -1.59 + i * .59
        box(f"CounterPanel{i}", (x, 1.255, .2), (x + .51, 1.29, .9), front, 1.1, "z", .014)
        box(f"CounterInset{i}", (x + .08, 1.24, .29), (x + .43, 1.26, .81), top, .9, "z", .01)

    place("vintage_radio_transceiver", (-1.22, 1.62, 1.055), 8, 1.0)
    place("tea_set_01", (.95, 1.62, 1.055), 25, .8)
    place("office_notepads", (-.45, 1.5, 1.057), 0, .9, keep=("yellow_pad",))
    place("Lantern_01", (1.27, 1.42, 1.055), 20)
    brass = plain("Brass", (0.72, 0.48, 0.18), .28, 1)
    cylinder("BellBase", (-.05, 1.36, 1.063), .05, .014, brass)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.042, location=(-.05, 1.36, 1.07))
    bell = bpy.context.active_object
    bell.scale.z = .75
    bell.data.materials.append(brass)
    bpy.ops.object.shade_smooth()
    cylinder("BellButton", (-.05, 1.36, 1.108), .006, .02, brass)


def key_rack():
    """Twelve cabin keys; the hook for cabin 7 is empty."""
    board = kit.haven_material("wood_table_001", (0.5, 0.30, 0.18), .8)
    brass = plain("Brass", (0.72, 0.48, 0.18), .28, 1)
    cream = plain("Cream", (.78, .70, .52), .6)
    ink = plain("Ink", (.03, .025, .02), .6)
    face = D - .08
    box("KeyBoard", (-1.5, face - .035, 1.38), (-.2, face, 2.12), board, 1.1, "x", .01)
    text("PINE GROVE CABINS", (-.85, face - .04, 2.04), .07, brass)
    for index in range(12):
        x = -1.38 + (index % 6) * .212
        z = 1.86 - (index // 6) * .27
        cylinder(f"Hook{index}", (x, face - .055, z), .006, .05, brass, "y", 12)
        text(str(index + 1), (x, face - .038, z + .045), .042, cream)
        if index + 1 == 7:
            continue
        box(f"Tag{index}", (x - .024, face - .066, z - .078), (x + .024, face - .06, z - .012), cream, 1, bevel=.002)
        text(str(index + 1), (x, face - .068, z - .046), .036, ink)
        cylinder(f"KeyShaft{index}", (x, face - .056, z - .12), .005, .085, brass, segments=12)
        box(f"KeyBit{index}", (x, face - .06, z - .16), (x + .02, face - .052, z - .138), brass, 1, bevel=.001)


def register():
    """The open guest register: cabin 7 is marked closed, though its key is gone."""
    paper = plain("Paper", (.80, .73, .58), .85)
    ink = plain("RegisterInk", (.025, .035, .10), .7)
    script = bpy.data.fonts.load(r"C:\Windows\Fonts\segoesc.ttf")
    box("RegisterCover", (-.02, 1.27, 1.056), (.56, 1.67, 1.066), plain("Leather", (.16, .035, .025), .5), 1, bevel=.003)
    box("RegisterLeft", (-.005, 1.283, 1.066), (.268, 1.657, 1.076), paper, 1, bevel=.003)
    box("RegisterRight", (.272, 1.283, 1.066), (.545, 1.657, 1.076), paper, 1, bevel=.003)
    left = ["August 1969", "1   Halloran, left early", "2   Voss, left early", "3   Archer party", "4   Archer party", "5   cancelled", "6   cancelled"]
    right = ["", "7   CLOSED - repairs", "8   cancelled", "9   Miss Pruitt", "10  cancelled", "11  cancelled", "12  E. Prizer, season"]
    for x, lines in ((.012, left), (.289, right)):
        for index, line in enumerate(lines):
            y = 1.62 - index * .049
            box(f"Rule{x}{index}", (x, y - .017, 1.0761), (x + .245, y - .0163, 1.0763), plain("Rule", (.35, .42, .52), .8), 1, bevel=0)
            if not line:
                continue
            curve = bpy.data.curves.new("Entry", "FONT")
            curve.body, curve.size, curve.font = line, .021, script
            curve.materials.append(ink)
            obj = bpy.data.objects.new("Entry", curve)
            bpy.context.collection.objects.link(obj)
            obj.location = (x + .004, y - .01, 1.0766)


def lathe(name, centre, profile, material, segments=48):
    """Turns (radius, height) pairs around a vertical axis."""
    verts, faces = [], []
    for radius, z in profile:
        for i in range(segments):
            a = math.tau * i / segments
            verts.append((centre[0] + radius * math.cos(a), centre[1] + radius * math.sin(a), z))
    for ring in range(len(profile) - 1):
        for i in range(segments):
            j = (i + 1) % segments
            faces.append((ring * segments + i, ring * segments + j, (ring + 1) * segments + j, (ring + 1) * segments + i))
    faces += [tuple(range(segments))[::-1], tuple(range((len(profile) - 1) * segments, len(profile) * segments))]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.materials.append(material)
    for polygon in mesh.polygons:
        polygon.use_smooth = len(polygon.vertices) == 4
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    edge = obj.modifiers.new("Edges", "EDGE_SPLIT")
    edge.split_angle = math.radians(38)
    return obj


def stove(x, y, iron):
    """A cast-iron potbelly stove, its door and glowing mica panes facing the room."""
    nickel = plain("Nickel", (.55, .50, .44), .25, 1)
    glow = plain("Mica", (1, .30, .06), .4, emission=9)
    for a in (45, 135, 225, 315):
        lx, ly = x + .19 * math.cos(math.radians(a)), y + .19 * math.sin(math.radians(a))
        lathe(f"StoveLeg{a}", (lx, ly), [(.034, .035), (.026, .06), (.018, .12), (.030, .19)], iron, 16)
    lathe("StoveBody", (x, y), [(.24, .17), (.27, .19), (.27, .225), (.225, .24), (.205, .33), (.205, .36), (.235, .375), (.24, .39), (.262, .47), (.275, .56), (.268, .65),
                                (.235, .74), (.20, .80), (.195, .84), (.225, .855), (.225, .88), (.17, .90), (.168, .97), (.215, .985), (.245, 1.0), (.245, 1.022), (.10, 1.03)], iron)
    lathe("StoveBand", (x, y), [(.274, .545), (.283, .55), (.283, .575), (.274, .58)], nickel)
    lathe("StovePipe", (x, y), [(.092, 1.028), (.092, 1.06), (.076, 1.065), (.076, H)], iron)
    front = x - .285
    box("StoveDoor", (front, y - .10, .43), (front + .06, y + .10, .67), iron, 1, bevel=.012)
    for i in range(4):
        z = .465 + i * .048
        box(f"StovePane{i}", (front - .004, y - .070, z), (front + .01, y + .070, z + .026), glow, 1, bevel=.004)
    box("StoveAsh", (x - .235, y - .075, .255), (x - .19, y + .075, .325), iron, 1, bevel=.008)
    cylinder("StoveKnob", (front - .02, y - .082, .55), .012, .05, nickel, "x", 16)
    cylinder("StoveAshKnob", (x - .25, y, .29), .012, .05, nickel, "x", 16)
    kettle = plain("Enamel", (.09, .16, .30), .22)
    kx, ky = x - .155, y - .04
    lathe("Kettle", (kx, ky), [(.074, 1.03), (.082, 1.042), (.080, 1.085), (.056, 1.118), (.027, 1.126), (.026, 1.133), (.009, 1.137), (.012, 1.148), (.003, 1.156)], kettle)
    spout = cylinder("KettleSpout", (kx, ky - .092, 1.092), .010, .085, kettle, segments=16)
    spout.rotation_euler = (math.radians(42), 0, 0)
    bpy.ops.mesh.primitive_torus_add(major_radius=.058, minor_radius=.0045, location=(kx, ky, 1.128), rotation=(0, math.pi / 2, 0))
    bpy.context.active_object.data.materials.append(nickel)


FRONT = 2.965


def book(name, y, z, thick, tall, deep, colour, title=None, front=FRONT, lean=0.0, flat=False, band=True):
    """One cloth-bound book: rounded spine toward the room, page block, gilt bands and an optional title."""
    cloth = plain(f"Cloth{colour}", colour, .62)
    paper = plain("PageEdges", (.70, .60, .42), .9)
    gilt = plain("Gilt", (.75, .52, .20), .35, .9)
    parts, half, steps = [], thick / 2, 10
    curve = [(front + .010 * (1 - math.sin(math.pi * i / steps)), -half + thick * i / steps) for i in range(steps + 1)]
    ring = curve + [(front + deep, half), (front + deep, -half)]
    mesh = bpy.data.meshes.new(name)
    n = len(ring)
    mesh.from_pydata([(px, py, h) for h in (0, tall) for px, py in ring], [],
                     [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)])
    mesh.materials.append(cloth)
    for polygon in mesh.polygons:
        polygon.use_smooth = polygon.index in range(2, 2 + steps)
    cover = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(cover)
    parts.append(cover)
    inset = min(.0035, thick * .16)
    parts.append(box(f"{name}Pages", (front + .014, -half + inset, .002), (front + deep - .002, half - inset, tall + .0008), paper, 1, bevel=0))
    if band:
        for h in (.10, .16, .84, .90):
            strip = bpy.data.meshes.new(f"{name}Band")
            pts = [(px - .0006, py) for px, py in curve]
            m = len(pts)
            strip.from_pydata([(px, py, tall * h + d) for d in (0, .0022) for px, py in pts], [], [(i, i + 1, m + i + 1, m + i) for i in range(m - 1)])
            strip.materials.append(gilt)
            obj = bpy.data.objects.new(strip.name, strip)
            bpy.context.collection.objects.link(obj)
            parts.append(obj)
    if title:
        size = min(thick * .56, tall * .66 / (len(title) * .62))
        words = text(title, (front - .0012, 0, tall / 2), size, gilt, "west", .0004)
        words.rotation_mode = "XYZ"
        words.rotation_euler = (math.pi / 2, math.pi / 2, -math.pi / 2)
        parts.append(words)
    pivot = bpy.data.objects.new(f"{name}Pivot", None)
    bpy.context.collection.objects.link(pivot)
    for part in parts:
        part.parent = pivot
    if flat:
        pivot.location, pivot.rotation_euler = (0, y - tall / 2, z + half), (-math.pi / 2, 0, 0)
    else:
        pivot.location, pivot.rotation_euler = (0, y, z), (lean, 0, 0)
    return pivot


SHELVES = {.10: .23, .37: .23, .64: .23, .91: .26, 1.21: .33, 1.58: .34}
CLOTHS = [(.23, .045, .035), (.04, .10, .085), (.27, .17, .06), (.055, .065, .13), (.33, .27, .18), (.12, .06, .035), (.09, .11, .05), (.02, .02, .022), (.20, .10, .11)]


def bookshelf():
    """Books sit on the shelf's own boards, whose heights were measured from the model."""
    place("wooden_bookshelf_worn", (W - .4, -2.1, 0), -90, .95)
    place("book_encyclopedia_set_01", (W - .42, -2.02, .912), -90, .9)
    pick = random.Random(46)

    def row(shelf, start, stop, loose=.12):
        y, index, leaning = start, 0, 0
        while True:
            thick = pick.choice((.018, .022, .027, .032, .038, .044))
            if y + thick > stop:
                return
            tall = min(SHELVES[shelf] - .025, pick.uniform(.155, .245))
            book(f"Book{shelf}{index}{start}", y + thick / 2, shelf + .001, thick, tall, min(.19, tall * .72), pick.choice(CLOTHS), front=FRONT + pick.uniform(0, .02), band=pick.random() < .6)
            y += thick + .0012 + (.004 if pick.random() < loose else 0)
            index += 1

    def pile(shelf, y, count):
        z = shelf + .001
        for i in range(count):
            thick, tall = pick.choice((.022, .028, .034)), pick.uniform(.19, .235)
            book(f"Pile{shelf}{y}{i}", y + pick.uniform(-.008, .008), z, thick, tall, .15, pick.choice(CLOTHS), front=FRONT + pick.uniform(0, .015), flat=True)
            z += thick + .001
        return z

    row(.10, -2.70, -2.05)
    pile(.10, -1.86, 5)
    row(.10, -1.70, -1.52)
    row(.37, -2.70, -2.31)
    row(.37, -2.02, -1.51)
    pile(.37, -2.17, 3)
    row(.64, -2.70, -1.96)
    top = pile(.64, -1.78, 3)
    place("brass_vase_01", (FRONT + .09, -1.58, .642), 0, .30)
    row(.91, -2.70, -2.52)
    row(.91, -1.96, -1.77)
    row(.91, -1.68, -1.51)
    row(1.21, -2.70, -2.475)
    row(1.21, -2.405, -2.105)
    row(1.21, -2.015, -1.86)
    row(1.58, -2.70, -2.28)
    pile(1.58, -2.12, 4)
    row(1.58, -1.93, -1.51)
    book("Lodges", -2.06, 1.211, .056, .285, .20, (.035, .13, .075), "LODGES OF THE LAKE COUNTRY", front=FRONT - .012)
    book("Ghosts", -2.44, 1.211, .044, .25, .18, (.012, .012, .015), "GHOSTS OF THE LAKE", front=FRONT - .010)
    book("Boats", -1.73, .911, .046, .215, .16, (.42, .045, .03), "SMALL BOATS", front=FRONT - .055)
    pile_top = pile(1.21, -1.685, 1)
    book("Shells", -1.685, pile_top, .050, .27, .19, (.05, .12, .27), "SEASHELLS OF THE WORLD", front=FRONT - .015, flat=True)
    place("lambis_shell", (FRONT + .08, -1.685, pile_top + .051), 80, .9)


def open_book(name, centre):
    """Lays an open book on the counter, in place of the register, for its close-up."""
    cx, cy, cz = centre
    parts = []
    width, height, steps = .205, .281, 24
    for side, sign in (("left", -1), ("right", 1)):
        verts, uvs = [], []
        for i in range(steps + 1):
            t = i / steps
            lift = .004 + .020 * math.sin(math.pi * min(1, t * 1.15) ** .55) * (1 - t * .55)
            for v in (0, 1):
                verts.append((cx + sign * (.002 + width * t), cy - height / 2 + height * v, cz + lift))
                uvs.append((t if sign > 0 else 1 - t, v))
        faces = [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) if sign > 0 else (2 * i + 1, 2 * i + 3, 2 * i + 2, 2 * i) for i in range(steps)]
        mesh = bpy.data.meshes.new(f"{name}{side}")
        mesh.from_pydata(verts, [], faces)
        layer = mesh.uv_layers.new(name="UVMap")
        for loop in mesh.loops:
            layer.data[loop.index].uv = uvs[loop.vertex_index]
        for polygon in mesh.polygons:
            polygon.use_smooth = True
        paper = plain(f"Print{name}{side}", (1, 1, 1), .85)
        image = paper.node_tree.nodes.new("ShaderNodeTexImage")
        image.image = bpy.data.images.load(os.path.join(kit.WORK, "pages", f"{name}_{side}.png"))
        shader = next(n for n in paper.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        paper.node_tree.links.new(image.outputs[0], shader.inputs["Base Color"])
        mesh.materials.append(paper)
        obj = bpy.data.objects.new(mesh.name, mesh)
        bpy.context.collection.objects.link(obj)
        parts.append(obj)
        block = plain("PageEdges", (.70, .60, .42), .9)
        parts.append(box(f"{name}{side}Block", (min(cx, cx + sign * (width - .002)), cy - height / 2 + .001, cz - .010), (max(cx, cx + sign * (width - .002)), cy + height / 2 - .001, cz + .0035), block, 1, bevel=0))
    colour = {"lodge": (.035, .13, .075), "shells": (.05, .12, .27), "boats": (.42, .045, .03), "ghosts": (.012, .012, .015)}[name]
    parts.append(box(f"{name}Cover", (cx - width - .008, cy - height / 2 - .007, cz - .015), (cx + width + .008, cy + height / 2 + .007, cz - .010), plain(f"Cloth{colour}", colour, .62), 1, bevel=.002))
    return parts


def dressing():
    place("vintage_telephone_wall_clock", (1.25, D - .08, 1.52), 0)
    place("hanging_picture_frame_02", (.35, D - .08, 1.86), 0)
    bpy.ops.mesh.primitive_plane_add(size=1, location=(.35, D - .102, 1.832), rotation=(math.pi / 2, 0, 0))
    photo = bpy.context.active_object
    photo.scale = (.594, .392, 1)
    paper = plain("Photograph", (1, 1, 1), .55)
    image = paper.node_tree.nodes.new("ShaderNodeTexImage")
    image.image = bpy.data.images.load(os.path.join(kit.WORK, "photo_lake.png"))
    shader = next(n for n in paper.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    paper.node_tree.links.new(image.outputs[0], shader.inputs["Base Color"])
    photo.data.materials.append(paper)
    place("fancy_picture_frame_01", (-2.35, D - .08, 1.8), 0, 1.15)
    place("drawer_cabinet", (-2.75, D - .36, 0), 0, .95)
    place("potted_plant_02", (-3.1, 2.35, 0), 40, .9)
    iron = plain("Iron", (.035, .033, .032), .55, .8)
    stove(2.85, .35, iron)
    box("Hearth", (2.25, -.3, 0), (W - .08, 1.0, .035), plain("Slate", (.07, .072, .075), .75), bevel=.008)
    place("Rockingchair_01", (2.35, -1.35, -.1), 58)
    bookshelf()
    place("vintage_binocular", (-3.42, 1.0, 1.03), 60)
    place("standing_picture_frame_01", (-3.05, 2.6, 1.32), 15)
    place("mantel_clock_01", (-2.55, D - .36, 1.79), 0, 1.0)
    place("life_jacket", (-W + .2, .15, 1.5), 90, .85)
    place("lifebuoy", (W - .16, 1.95, 1.75), -90, .9)
    place("painted_wooden_bench", (-3.15, -1.0, 0), 90)
    place("throw_pillows_01", (-3.2, -1.0, .46), 90, .75)
    place("fishermans_hat", (-2.95, 1.35, 1.03), 30)
    place("round_wooden_table_01", (-2.6, 1.3, 0), 0, .62)
    place("lambis_shell", (-2.45, 1.2, .625), 35, 1.5)
    place("vintage_oil_lamp", (-2.72, 1.45, .62), 0, .72)
    place("vintage_suitcase", (-1.35, -2.55, 0), 170, .9)
    place("wicker_basket_01", (1.35, 2.72, 0), 10, 1.5)
    box("RugEdge", (-1.35, -1.55, .001), (1.45, .7, .012), kit.haven_material("fabric_pattern_07", (.30, .07, .05)), .28, bevel=.004)
    box("RugField", (-1.18, -1.38, .003), (1.28, .53, .015), kit.haven_material("fabric_pattern_07", (.62, .24, .13)), .22, bevel=.004)
    for name, x, y in (("A", -.15, 1.35), ("B", 0, -1.45)):
        shade = plain("Shade", (.05, .16, .13), .3, .3)
        cylinder(f"Cord{name}", (x, y, H - .32), .006, .56, iron, segments=8)
        bpy.ops.mesh.primitive_cone_add(radius1=.19, radius2=.04, depth=.15, location=(x, y, H - .64), end_fill_type="NOTHING")
        cone = bpy.context.active_object
        cone.data.materials.append(shade)
        cone.modifiers.new("Solid", "SOLIDIFY").thickness = .005
        bpy.ops.object.shade_smooth()
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.035, location=(x, y, H - .70))
        bpy.context.active_object.data.materials.append(plain("Bulb", (1, .72, .38), .3, emission=28))
        light(f"Pendant{name}", "POINT", (x, y, H - .78), 62, (1, .70, .40), .06)


def lighting():
    kit.sky("lake_pier", .62, 90, (1.0, .56, .40))
    light("Sunset", "SUN", (0, 0, 5), 11, (1, .43, .17), .015, target=(6.0, 1.3, 3.1))
    light("OilLamp", "POINT", (-2.72, 1.45, 1.02), 26, (1, .56, .24), .03)
    light("StoveGlow", "POINT", (2.35, .35, .42), 14, (1, .33, .10), .08)
    light("RoomFill", "AREA", (0, -.4, H - .42), 46, (1, .74, .50), 3.2, target=(0, -.4, 0))
    light("CeilingBounce", "AREA", (0, -.3, .5), 26, (1, .62, .38), 3.0, target=(0, -.3, 3))
    light("WindowCool", "AREA", (-W + .3, .2, 1.65), 26, (.62, .70, 1.0), 1.8, target=(2, .2, 1.1))
    light("Shelf", "AREA", (2.0, -2.1, 2.45), 15, (1, .74, .46), .5, target=(3.1, -2.1, 1.1))
    for name, x in (("Rack", -.85), ("Phone", 1.15)):
        light(name, "AREA", (x, 2.2, 2.5), 13, (1, .74, .46), .35, target=(x, 3.1, 1.6))
    for obj in bpy.data.objects:
        if obj.type == "LIGHT" and obj.data.type == "AREA":
            obj.visible_camera = False
            obj.visible_glossy = False

def main():
    mode = sys.argv[sys.argv.index("--") + 1]
    kit.reset()
    shell()
    counter()
    key_rack()
    register()
    dressing()
    lighting()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(kit.WORK, "room_office.blend"))
    if mode == "preview":
        kit.cycles(72)
        for name, eye, target, lens in (
            ("north", VIEWPOINTS["door"], (0, 3, 1.35), 19), ("west", (1.2, -.6, 1.55), (-3.6, .3, 1.3), 19),
            ("east", (-1.3, -.8, 1.55), (3.6, -.4, 1.2), 19), ("south", (.4, 1.0, 1.55), (.2, -3, 1.3), 19)):
            kit.camera(eye, target, lens)
            kit.render(os.path.join(kit.WORK, "previews", f"office_{name}.png"), 960, 540)
    if mode == "closeups":
        kit.cycles(160)
        target = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms")
        for name, eye, look, lens in (("keys", (-.85, 2.02, 1.70), (-.85, 3.0, 1.74), 25), ("register", (.27, 1.20, 1.55), (.27, 1.465, 1.07), 26)):
            kit.camera(eye, look, lens)
            kit.render(os.path.join(target, f"close_{name}.png"), 1920, 1080)
    if mode == "phones":
        import phones
        phones.close_up("phone_office", (1.05, D - 1.12, 1.62), (1.25, D, 1.63), 28)
    if mode == "books":
        kit.cycles(96)
        for obj in bpy.data.objects:
            if obj.name.startswith(("Register", "Rule", "Entry", "Bell")):
                obj.hide_render = True
        light("Reading", "AREA", (-.35, 1.0, 1.95), 7, (1, .80, .56), .35, target=(.27, 1.48, 1.07))
        target = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms")
        for name in ("lodge", "shells", "boats", "ghosts"):
            parts = open_book(name, (.27, 1.47, 1.071))
            kit.camera((.27, 1.33, 1.60), (.27, 1.462, 1.07), 37)
            kit.render(os.path.join(target, f"close_book_{name}.png"), 1920, 1200)
            for part in parts:
                part.hide_render = True
    if mode == "shelf":
        kit.cycles(48)
        kit.camera(VIEWPOINTS["shelf"], (3.1, -2.1, 1.25), 26)
        kit.render(os.path.join(kit.WORK, "previews", "shelf.png"), 1200, 900)
        kit.camera(VIEWPOINTS["stove"], (2.85, .35, .75), 26)
        kit.render(os.path.join(kit.WORK, "previews", "stove.png"), 1200, 900)
    if mode in ("draft", "pano"):
        final = mode == "pano"
        kit.cycles(72 if final else 40)
        target = os.path.join(kit.WORK, "final" if final else "draft")
        for name, eye in VIEWPOINTS.items():
            kit.camera(eye, panorama=True)
            kit.render(os.path.join(target, f"office_{name}.png"), 8192 if final else 2048, 4096 if final else 1024)
    if mode == "speed":
        import time
        kit.cycles(32)
        kit.camera(VIEWPOINTS["door"], panorama=True)
        started = time.time()
        kit.render(os.path.join(kit.WORK, "previews", "pano_test.png"), 2048, 1024)
        print("RENDERED seconds", time.time() - started)
    print("ROOM_OK", mode)


main()
