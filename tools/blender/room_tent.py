"""Madame Tarantella's Prophecy Tent: the field outside, the parlor, and what is behind the curtain.

blender -b --python tools/blender/room_tent.py -- preview | draft | pano | papers [names...]
The parlor door is south (-Y) and the curtain to the back room is in the north wall.
The field is a separate set with the tent standing at the origin.
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
from kit import box, cylinder, light, place, plain, text
from mathutils import Matrix, Vector

INSIDE = {"parlor": (0.0, -2.15, 1.55), "table": (0.0, -0.62, 1.24), "back": (0.35, 3.95, 1.55)}
OUTSIDE = {"field": (0.3, -8.2, 1.58), "generator": (4.4, -5.4, 1.45)}
W, D = 3.0, 3.0
TABLE = (0.0, 0.7)
PAGES = os.path.join(kit.WORK, "pages")
pick = random.Random(1969)


def mesh_object(name, verts, faces, material, smooth=True, uvs=None, thickness=0.0):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.materials.append(material)
    if uvs:
        layer = mesh.uv_layers.new(name="UVMap")
        for loop in mesh.loops:
            layer.data[loop.index].uv = uvs[loop.vertex_index]
    for polygon in mesh.polygons:
        polygon.use_smooth = smooth
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    if thickness:
        obj.modifiers.new("Solid", "SOLIDIFY").thickness = thickness
    return obj


def lathe(name, centre, profile, material, segments=48, squash=1.0):
    """Turns (radius, height) pairs around a vertical axis."""
    verts, faces = [], []
    for radius, z in profile:
        verts += [(centre[0] + radius * math.cos(math.tau * i / segments), centre[1] + squash * radius * math.sin(math.tau * i / segments), z) for i in range(segments)]
    for ring in range(len(profile) - 1):
        for i in range(segments):
            j = (i + 1) % segments
            faces.append((ring * segments + i, ring * segments + j, (ring + 1) * segments + j, (ring + 1) * segments + i))
    obj = mesh_object(name, verts, faces, material)
    edge = obj.modifiers.new("Edges", "EDGE_SPLIT")
    edge.split_angle = math.radians(38)
    return obj


def tube(name, points, radius, material, resolution=6):
    """A smooth pipe, hose, rope or cable through a list of points."""
    curve = bpy.data.curves.new(name, "CURVE")
    curve.dimensions, curve.bevel_depth, curve.bevel_resolution, curve.resolution_u = "3D", radius, resolution, 12
    spline = curve.splines.new("NURBS")
    spline.points.add(len(points) - 1)
    for point, co in zip(spline.points, points):
        point.co = (*co, 1)
    spline.use_endpoint_u, spline.order_u = True, 3
    curve.materials.append(material)
    obj = bpy.data.objects.new(name, curve)
    bpy.context.collection.objects.link(obj)
    return obj


def picture(name, page, centre, width, height, turn=0.0, flat=False, rough=.8, glow=0.0):
    """A printed sheet, upright and facing south by default, or lying flat."""
    paper = plain(f"Picture{page}{glow}", (1, 1, 1), rough)
    shader = next(n for n in paper.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    if not shader.inputs["Base Color"].is_linked:
        image = paper.node_tree.nodes.new("ShaderNodeTexImage")
        image.image = bpy.data.images.load(os.path.join(PAGES, f"{page}.png"))
        paper.node_tree.links.new(image.outputs[0], shader.inputs["Base Color"])
        if glow:
            paper.node_tree.links.new(image.outputs[0], shader.inputs["Emission Color"])
            shader.inputs["Emission Strength"].default_value = glow
    w, h = width / 2, height / 2
    verts = [(-w, -h, 0), (w, -h, 0), (w, h, 0), (-w, h, 0)] if flat else [(-w, 0, -h), (w, 0, -h), (w, 0, h), (-w, 0, h)]
    obj = mesh_object(name, verts, [(0, 1, 2, 3)], paper, False, [(0, 0), (1, 0), (1, 1), (0, 1)])
    obj.location, obj.rotation_euler = centre, (0, 0, math.radians(turn))
    return obj


def drape(name, start, end, top, material, folds=5.5, depth=.055, bottom=0.0, inward=1, gather=0.0, tile=1.3):
    """Hanging cloth between two floor points, with uneven pleats that deepen toward the hem."""
    a, b = Vector((*start, 0)), Vector((*end, 0))
    along = b - a
    length = along.length
    along.normalize()
    out = Vector((-along.y, along.x, 0)) * inward
    columns, rows = max(24, int(length * folds * 14)), 22
    shift, wobble = pick.uniform(0, 9), [pick.uniform(.8, 1.25) for _ in range(4)]
    verts, uvs, faces = [], [], []
    for r in range(rows + 1):
        v = r / rows
        z = bottom + (top - bottom) * v
        fall = 1 - v
        for c in range(columns + 1):
            u = c / columns
            s = u * length
            phase = s * folds * math.tau + shift + .5 * math.sin(s * 2.1 * wobble[0] + shift) + .35 * math.sin(s * 5.3 * wobble[1])
            deep = depth * (.45 + .75 * fall) * (1 + .3 * math.sin(s * 3.1 * wobble[2] + 1))
            pull = gather * math.sin(math.pi * min(1, fall * 1.25)) * (u - (1 if gather > 0 else 0)) * length
            p = a + along * (s + pull + .012 * math.sin(phase * .5 + v * 5)) + out * (deep * math.sin(phase) + .02 * math.sin(v * 4 + s))
            verts.append((p.x, p.y, z))
            uvs.append((s * 1.35 / tile, z / tile))
    for r in range(rows):
        for c in range(columns):
            i = r * (columns + 1) + c
            faces.append((i, i + 1, i + columns + 2, i + columns + 1))
    return mesh_object(name, verts, faces, material, True, uvs)


def swag(name, start, end, z, material, drop=.32, depth=.10, inward=1):
    """A scalloped valance along the top of a wall."""
    a, b = Vector((*start, 0)), Vector((*end, 0))
    along = (b - a)
    count = max(1, round(along.length / .85))
    out = Vector((-along.y, along.x, 0)).normalized() * inward
    for k in range(count):
        verts, faces, uvs = [], [], []
        for i in range(25):
            u = i / 24
            base = a + along * ((k + u) / count)
            belly = math.sin(math.pi * u)
            for j in range(11):
                v = j / 10
                p = base + out * (depth * (.35 + belly * (.6 + .16 * math.sin(v * 16))) + .02)
                verts.append((p.x, p.y, z - v * (.09 + drop * belly)))
                uvs.append((u * .8, v * .4))
        for i in range(24):
            for j in range(10):
                q = i * 11 + j
                faces.append((q, q + 1, q + 12, q + 11))
        mesh_object(f"{name}{k}", verts, faces, material, True, uvs)
        gold = plain("Gold", (.72, .46, .14), .35, .9)
        edge = [a + along * ((k + i / 16) / count) + out * (depth * (.35 + math.sin(math.pi * i / 16) * .74) + .024) for i in range(17)]
        tube(f"{name}Trim{k}", [(p.x, p.y, z - .09 - drop * math.sin(math.pi * i / 16)) for i, p in enumerate(edge)], .009, gold, 3)
        knot = a + along * (k / count) + out * .06
        lathe(f"{name}Tassel{k}", (knot.x, knot.y), [(.004, z - .06), (.022, z - .08), (.022, z - .11), (.010, z - .13), (.026, z - .16), (.030, z - .33), (.0, z - .335)], gold, 14)


def parlor():
    wine = kit.haven_material("velour_velvet", (.52, .055, .10), 1.0)
    plum = kit.haven_material("velour_velvet", (.42, .11, .40), 1.0)
    dark = kit.haven_material("velour_velvet", (.10, .16, .34), 1.0)
    gold_cloth = kit.haven_material("crepe_satin", (.72, .46, .14), .8)
    top = 2.62
    box("Ground", (-W - .3, -D - .3, -.1), (W + .3, 7.4, 0), kit.haven_material("dirty_carpet", (.80, .58, .48), 1.0), 2.2, "y", 0)
    drape("WallW", (-W, -D), (-W, D), top, wine, inward=-1)
    drape("WallE", (W, D), (W, -D), top, wine, inward=-1)
    drape("WallNa", (-W, D), (1.12, D), top, plum, inward=-1)
    drape("WallNb", (2.32, D), (W, D), top, plum, inward=-1)
    drape("CurtainL", (1.02, D - .07), (1.74, D - .07), top - .1, dark, folds=8, depth=.045, inward=-1)
    drape("CurtainR", (1.70, D - .10), (2.42, D - .10), top - .1, dark, folds=8, depth=.045, inward=-1)
    drape("WallSa", (-W, -D), (-.62, -D), top, plum)
    drape("WallSb", (.62, -D), (W, -D), top, plum)
    canvas = kit.haven_material("rough_linen", (.62, .50, .36), 1.0)
    drape("FlapL", (-.72, -D - .06), (.03, -D - .06), top, canvas, folds=3, depth=.03)
    drape("FlapR", (-.03, -D - .1), (.72, -D - .1), top, canvas, folds=3, depth=.03)
    rail = plain("Gold", (.72, .46, .14), .35, .9)
    cylinder("Rail", (1.72, D - .09, top - .08), .018, 1.5, rail, "x")
    for name, a, b in (("SwagN", (-W, D - .08), (1.05, D - .08)), ("SwagN2", (2.4, D - .08), (W, D - .08))):
        swag(name, a, b, top + .02, gold_cloth, inward=-1)
    swag("SwagW", (-W + .08, -D), (-W + .08, D), top + .02, gold_cloth, inward=-1)
    swag("SwagE", (W - .08, D), (W - .08, -D), top + .02, gold_cloth, inward=-1)
    swag("SwagS", (-W, -D + .08), (W, -D + .08), top + .02, gold_cloth)

    # The roof: striped gores swept up to the king pole.
    ring = []
    for i in range(33):
        ring.append((-W + 2 * W * i / 32, -D))
    ring += [(W, -D + 2 * D * i / 32) for i in range(1, 33)] + [(W - 2 * W * i / 32, D) for i in range(1, 33)] + [(-W, D - 2 * D * i / 32) for i in range(1, 32)]
    stripes = (kit.haven_material("rough_linen", (.40, .075, .07), 1.0), kit.haven_material("rough_linen", (.78, .62, .40), 1.0))
    peak = Vector((0, .7, 4.3))
    for g in range(0, len(ring), 4):
        verts, faces, uvs = [], [], []
        for i in range(5):
            x, y = ring[(g + i) % len(ring)]
            for j in range(15):
                t = j / 14
                sag = (t ** .8)
                bulge = .10 * math.sin(math.pi * i / 4) * math.sin(math.pi * min(1, t * 1.05))
                verts.append((x + (peak.x - x) * t, y + (peak.y - y) * t, top + (peak.z - top) * sag ** 1.35 - bulge))
                uvs.append((i * .25, t * 2.2))
        for i in range(4):
            for j in range(14):
                q = i * 15 + j
                faces.append((q, q + 15, q + 16, q + 1))
        mesh_object(f"Gore{g}", verts, faces, stripes[g // 4 % 2], True, uvs)
    wood = kit.haven_material("wood_table_001", (.55, .34, .20), 1.0)
    for x, y in ((-W + .14, -D + .14), (W - .14, -D + .14), (-W + .14, D - .14), (W - .14, D - .14)):
        cylinder(f"Pole{x}{y}", (x, y, top / 2), .045, top, wood)
        lathe(f"Finial{x}{y}", (x, y), [(.0, top + .12), (.04, top + .09), (.055, top + .04), (.03, top)], rail, 20)

    # Rugs
    box("RugEdge", (-1.75, -1.35, .001), (1.75, 2.2, .010), kit.haven_material("fabric_pattern_05", (.30, .05, .06), 1.0), .5, bevel=.004)
    box("RugField", (-1.6, -1.2, .002), (1.6, 2.05, .014), kit.haven_material("floral_jacquard", (1.0, .40, .26), 1.0), .7, bevel=.004)

    # The séance table: a cloth to the floor, a second square one over it.
    cx, cy = TABLE
    r = .66
    cloth = kit.haven_material("velour_velvet", (.26, .14, .46), 1.0)
    verts, uvs, faces, n = [], [], [], 220
    profile = [(0, .772), (.3, .772), (.6, .772), (.645, .770), (.664, .755), (.672, .70), (.69, .5), (.715, .25), (.745, .02)]
    for radius, z in profile:
        for i in range(n):
            a = math.tau * i / n
            fall = max(0, (.755 - z) / .75)
            ruffle = fall ** .7 * (.040 * math.sin(a * 17) + .015 * math.sin(a * 29 + 1))
            verts.append((cx + (radius + ruffle) * math.cos(a), cy + (radius + ruffle) * math.sin(a), z))
            uvs.append((math.cos(a) * radius, math.sin(a) * radius) if z > .75 else (a * r / 1.1, z))
    for k in range(len(profile) - 1):
        for i in range(n):
            j = (i + 1) % n
            faces.append((k * n + i, k * n + j, (k + 1) * n + j, (k + 1) * n + i)[::-1])
    mesh_object("TableCloth", verts, faces, cloth, True, uvs)
    over = kit.haven_material("quatrefoil_jacquard_fabric", (.66, .42, .16), .8)
    steps, verts, faces, uvs = 36, [], [], []
    for i in range(steps + 1):
        for j in range(steps + 1):
            u, v = (i / steps - .5) * 1.12, (j / steps - .5) * 1.12
            x, y = (u + v) * .7071, (v - u) * .7071
            dist = math.hypot(x, y)
            z = .7755
            if dist > .655:
                k = .668 / dist
                z = .772 - (dist - .655) * .98
                x, y = x * k * (1 + (dist - .655) * .12), y * k * (1 + (dist - .655) * .12)
            verts.append((cx + x, cy + y, z))
            uvs.append((u * 1.4, v * 1.4))
    for i in range(steps):
        for j in range(steps):
            q = i * (steps + 1) + j
            faces.append((q, q + steps + 1, q + steps + 2, q + 1))
    mesh_object("Overlay", verts, faces, over, True, uvs, .002)

    brass = plain("Brass", (.72, .48, .18), .26, 1)
    lathe("BallStand", (cx, cy + .04), [(.0, .777), (.082, .778), (.086, .786), (.060, .796), (.040, .810), (.052, .826), (.066, .838), (.060, .842), (.046, .832)], brass)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=64, ring_count=32, radius=.092, location=(cx, cy + .04, .922))
    ball = bpy.context.active_object
    ball.name = "Crystal"
    glass = plain("CrystalGlass", (.96, .98, 1.0), .0, transmission=1.0)
    next(n for n in glass.node_tree.nodes if n.type == "BSDF_PRINCIPLED").inputs["IOR"].default_value = 1.5
    ball.data.materials.append(glass)
    bpy.ops.object.shade_smooth()
    mirror = plain("LittleMirror", (.92, .92, .92), .02, 1)
    tilt = box("LittleMirror", (-.035, -.002, -.024), (.035, .002, .024), mirror, 1, bevel=.001)
    tilt.location, tilt.rotation_euler = (cx + .10, cy - .05, .803), (math.radians(-24), 0, math.radians(14))
    # Cards laid out face down, three turned up
    back, front = plain("CardBack", (.12, .025, .06), .5), plain("CardFace", (.80, .70, .50), .6)
    for i, (dx, dy, turn, up) in enumerate(((-.30, -.27, 9, 1), (-.20, -.31, 4, 0), (-.10, -.33, -2, 1), (.32, -.18, -24, 0), (.325, -.176, -31, 0))):
        card = box(f"Card{i}", (-.034, -.058, 0), (.034, .058, .0012), front if up else back, 1, bevel=.0004)
        card.location, card.rotation_euler = (cx + dx, cy + dy, .779 + i * .0003), (0, 0, math.radians(turn))
        if up:
            sun = cylinder(f"CardSun{i}", (cx + dx, cy + dy, .7809 + i * .0003), .016, .0004, plain("CardInk", (.45, .06, .05), .6), segments=8 + i)
            sun.rotation_euler.z = .3
    place("brass_goblets", (cx + .36, cy + .27, .776), 40, .72, keep=("goblet_02",))
    dish = lathe("Dish", (cx + .24, cy - .36), [(.0, .780), (.055, .780), (.082, .797), (.086, .799), (.080, .796), (.052, .784), (.0, .784)], brass)
    for i in range(6):
        cylinder(f"Coin{i}", (cx + .24 + pick.uniform(-.035, .035), cy - .36 + pick.uniform(-.035, .035), .786 + i * .0015), .012, .0016, plain("Silver", (.7, .7, .68), .3, 1), segments=20)

    wax, flame = plain("Wax", (.86, .76, .58), .45), plain("Flame", (1, .56, .16), .5, emission=42)
    def candle(x, y, z, tall, thick=.013):
        cylinder("Candle", (x, y, z + tall / 2), thick, tall, wax, segments=20)
        lathe("Flame", (x, y), [(.0, z + tall + .012), (.0045, z + tall + .018), (.0055, z + tall + .026), (.003, z + tall + .038), (.0, z + tall + .048)], flame, 12)
        light("CandleLight", "POINT", (x, y, z + tall + .05), 2.6, (1, .54, .22), .012)
    for x, y, tall in ((-.42, .30, .20), (-.50, .18, .13), (.50, .02, .16)):
        lathe("CandleCup", (cx + x, cy + y), [(.0, .777), (.036, .777), (.038, .786), (.018, .792), (.018, .81), (.022, .822), (.0, .822)], brass, 24)
        candle(cx + x, cy + y, .82, tall)

    # Furniture around the edges
    place("GothicCabinet_01", (-2.05, 2.45, 0), 0, .95)
    place("brass_vase_03", (-2.45, 2.42, 2.24), 0, .8)
    place("marble_bust_01", (-1.62, 2.42, 2.24), -12, .7)
    place("ornate_mirror_01", (-W + .13, .55, 1.62), 90, 1.55)
    place("side_table_01", (-2.62, -.75, 0), 90)
    place("brass_candleholders", (-2.62, -.72, .55), 90, .55)
    for y, z in ((-.97, .55 + .44), (-.72, .55 + .33)):
        pass
    place("chinese_screen_panels", (2.35, -2.25, 0), 215, 1.1)
    place("Ottoman_01", (1.75, -1.75, 0), 24)
    place("throw_pillows_01", (-1.95, -2.1, 0), 35, 1.0)
    place("treasure_chest", (2.45, 2.35, 0), -28, .8)
    picture("StarChart", "chart", (W - .16, .75, 1.52), 1.18, 1.6, -90)
    cylinder("ChartRod", (W - .15, .75, 2.33), .014, 1.32, rail, "y")
    place("lantern_chandelier_01", (cx, cy + .02, 3.05), 0, 1.0)
    tube("ChandelierRope", [(cx, cy + .02, 3.04), (cx, cy + .02, 4.2)], .008, rail, 3)
    place("brass_diya_lantern", (-1.35, -1.15, 1.95), 0, 1.4)
    tube("DiyaChain", [(-1.35, -1.15, 2.47), (-1.35, -1.15, 3.2)], .004, rail, 3)
    light("Diya", "POINT", (-1.35, -1.15, 2.12), 3, (1, .55, .24), .05)

    # Chairs: Nancy sits at the south side.
    place("dining_chair_02", (cx, cy + .98, 0), 0)
    place("dining_chair_02", (cx - .85, cy + .72, 0), 46)

    # The pipe mouth hidden under the edge of the rug
    iron = plain("Iron", (.05, .048, .045), .5, .8)
    lathe("Vent", (1.28, -.55), [(.12, .016), (.135, .016), (.140, .030), (.128, .034), (.112, .030), (.110, -.05)], iron, 40)
    cylinder("VentDark", (1.28, -.55, .010), .112, .012, plain("Void", (.002, .002, .002), 1))
    for i in range(5):
        box(f"VentBar{i}", (1.28 - .10, -.55 - .075 + i * .036, .022), (1.28 + .10, -.55 - .067 + i * .036, .030), iron, 1, bevel=.001)
    flap = mesh_object("RugFlap", [(1.10, -.80, .018), (1.62, -.80, .018), (1.62, -.30, .018), (1.14, -.36, .018), (1.40, -.80, .15), (1.42, -.36, .12)], [(1, 2, 5, 4)], kit.haven_material("fabric_pattern_05", (.30, .05, .06), 1.0), True)


def parlor_lights():
    cx, cy = TABLE
    light("Chandelier", "POINT", (cx, cy + .02, 2.62), 120, (1, .66, .38), .12)
    light("TableGlow", "AREA", (cx, cy - .1, 2.1), 24, (1, .72, .46), .5, target=(cx, cy, .7))
    light("SideCandle", "POINT", (-2.5, -.72, 1.16), 16, (1, .54, .22), .04)
    light("Cabinet", "AREA", (-1.8, 1.2, 2.3), 34, (1, .66, .42), .5, target=(-2.05, 2.5, 1.2))
    light("Chart", "AREA", (1.7, .75, 2.4), 20, (1, .74, .50), .4, target=(W, .75, 1.5))
    light("CurtainEdge", "AREA", (1.5, 1.7, 2.35), 24, (.62, .62, 1.0), .5, target=(1.75, 2.95, 1.2))
    light("Violet", "AREA", (1.6, -1.8, 2.4), 30, (.72, .46, 1.0), 1.2, target=(1.2, -.4, 0))
    light("FloorFill", "AREA", (0, -1.6, 2.5), 34, (1, .62, .40), 1.8, target=(0, -.9, 0))
    light("RoofFill", "AREA", (0, .4, 2.0), 20, (1, .58, .34), 2.4, target=(0, .5, 4.2))


def back_room():
    """Bare canvas, a bulb, a desk of secrets and a one-man storm."""
    y0, y1, h = 3.12, 7.1, 2.55
    canvas = kit.haven_material("rough_linen", (1.0, .80, .54), 1.0)
    hessian = kit.haven_material("hessian_230", (.70, .55, .38), .8)
    wood = kit.haven_material("wood_planks_dirt", (.80, .62, .44), 1.0)
    table = kit.haven_material("wood_table_001", (.70, .46, .28), 1.0)
    drape("BackW", (-W, y0), (-W, y1), h, canvas, folds=1.1, depth=.06, inward=-1)
    drape("BackE", (W, y1), (W, y0), h, canvas, folds=1.1, depth=.06, inward=-1)
    drape("BackN", (-W, y1), (W, y1), h, canvas, folds=1.1, depth=.06, inward=-1)
    drape("BackSa", (-W, y0), (1.05, y0), h, hessian, folds=2, depth=.03)
    drape("BackSb", (2.38, y0), (W, y0), h, hessian, folds=2, depth=.03)
    drape("BackCurtain", (1.0, y0 + .06), (2.42, y0 + .06), h - .1, kit.haven_material("velour_velvet", (.055, .035, .10), 1.0), folds=6, depth=.04)
    mesh_object("BackRoof", [(-W, y0, h), (W, y0, h), (W, 5.1, h + .75), (-W, 5.1, h + .75), (W, y1, h), (-W, y1, h)], [(0, 1, 2, 3), (3, 2, 4, 5)], canvas, False,
                [(0, 0), (4, 0), (4, 1.6), (0, 1.6), (4, 3.2), (0, 3.2)])
    for x in (-W, W):
        mesh_object(f"Gable{x}", [(x * .985, y0 - .5, h - .15), (x * .985, y1 + .5, h - .15), (x * .985, 5.1, h + 1.0)], [(0, 1, 2)], canvas, False, [(0, 0), (3, 0), (1.5, .7)])
    cylinder("RidgePole", (0, 5.1, h + .68), .05, 2 * W, table, "x")
    for x in (-W + .12,):
        cylinder(f"BackPole{x}", (x, 5.1, (h + .7) / 2), .045, h + .7, table)
    for i in range(14):
        box(f"Duckboard{i}", (-2.7 + i * .39, 3.45, .002), (-2.7 + i * .39 + .33, 6.85, .028), wood, 1.8, "y")

    iron, rust = plain("Iron", (.05, .048, .045), .5, .8), plain("Sheet", (.34, .33, .32), .34, 1)
    brass, leather = plain("Brass", (.72, .48, .18), .26, 1), plain("Leather", (.16, .06, .03), .55)
    # Bellows: two boards and pleated leather
    bx, by = -2.15, 6.05
    box("BellowsStand", (bx - .42, by - .55, .03), (bx + .42, by + .55, .30), table, 1.2)
    lathe("BellowsLeather", (bx, by), [(.36 + (.055 if i % 2 else 0), .34 + i * .047) for i in range(13)], leather, 40, 1.3)
    for z in (.30, .90):
        box(f"BellowsBoard{z}", (bx - .43, by - .56, z), (bx + .43, by + .56, z + .045), table, .9, bevel=.01)
    # The great pipe rises, bends and dives into the ground toward the parlor
    tin = plain("PipeTin", (.42, .40, .37), .38, 1)
    tube("GreatPipe", [(-1.72, 6.05, .55), (-1.35, 6.1, .55), (-1.18, 6.1, .60), (-1.10, 6.1, .85), (-1.10, 6.1, 1.4), (-1.10, 6.1, 2.05), (-1.02, 6.1, 2.24), (-.80, 6.1, 2.28), (-.55, 6.1, 2.28), (-.32, 6.1, 2.24), (-.22, 6.1, 2.05), (-.22, 6.1, 1.2), (-.22, 6.1, .02)], .135, tin, 10)
    for x, z in ((-1.10, .95), (-1.10, 1.9), (-.22, 1.9), (-.22, .5), (-.22, .06)):
        lathe(f"PipeBand{x}{z}", (x, 6.1), [(.136, z), (.150, z + .004), (.150, z + .05), (.136, z + .054)], iron, 40)
    bpy.ops.mesh.primitive_torus_add(major_radius=.12, minor_radius=.013, location=(-1.10, 5.90, 1.42), rotation=(math.pi / 2, 0, 0))
    bpy.context.active_object.data.materials.append(plain("ValveRed", (.45, .035, .025), .4))
    for a in (0, 60, 120):
        spoke = cylinder(f"Spoke{a}", (-1.10, 5.90, 1.42), .008, .23, plain("ValveRed", (.45, .035, .025), .4))
        spoke.rotation_euler.y = math.radians(a)
    cylinder("ValveStem", (-1.10, 5.95, 1.42), .014, .12, brass, "y")
    # Thunder sheet hung from a frame
    for x in (.12, 1.18):
        box(f"FramePost{x}", (x - .035, 6.42, .02), (x + .035, 6.49, 2.4), table, 1)
    box("FrameTop", (.05, 6.41, 2.33), (1.25, 6.50, 2.41), table, 1)
    verts, faces = [], []
    for i in range(31):
        for j in range(31):
            u, v = i / 30, j / 30
            verts.append((.22 + .86 * u, 6.44 + .030 * math.sin(v * 5.2 + u * 1.6) + .012 * math.sin(u * 8 + v * 3), 2.24 - 1.72 * v))
    faces = [(i * 31 + j, i * 31 + j + 1, i * 31 + j + 32, i * 31 + j + 31) for i in range(30) for j in range(30)]
    mesh_object("ThunderSheet", verts, faces, rust, True, None, .002)
    for x in (.32, .98):
        tube(f"SheetRope{x}", [(x, 6.455, 2.24), (x, 6.455, 2.36)], .008, leather, 3)
    # Rain drum: a barrel of dried peas on a crank
    drum = cylinder("RainDrum", (-.62, 5.72, .72), .23, .62, kit.haven_material("wood_table_001", (.60, .36, .20), .8), "x", 40)
    for x in (-.90, -.62, -.34):
        lathe_ring = cylinder(f"DrumBand{x}", (x, 5.72, .72), .234, .035, iron, "x", 40)
    for x in (-1.0, -.24):
        box(f"DrumLeg{x}", (x - .03, 5.5, .02), (x + .03, 5.94, .10), table, 1)
        box(f"DrumPost{x}", (x - .03, 5.68, .1), (x + .03, 5.76, .78), table, 1)
    # The lever board
    box("LeverBoard", (-1.22, 5.10, .02), (.12, 5.36, .84), table, 1.1, "z", .012)
    box("LeverTop", (-1.26, 5.06, .84), (.16, 5.40, .885), table, .9, "x", .01)
    cream, ink = plain("Cream", (.78, .70, .52), .6), plain("Ink", (.03, .025, .02), .6)
    for i, name in enumerate(("PIPE", "BELLOWS", "SHEET", "VALVE", "RAIN")):
        x = -1.06 + i * .255
        box(f"LeverSlot{i}", (x - .018, 5.12, .884), (x + .018, 5.34, .888), plain("Void", (.002, .002, .002), 1), 1, bevel=0)
        arm = cylinder(f"Lever{i}", (x, 5.29, 1.03), .011, .30, brass, segments=16)
        arm.rotation_euler.x = math.radians(-14)
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.030, location=(x, 5.326, 1.185))
        bpy.context.active_object.data.materials.append(plain("Knob", (.02, .02, .022), .2))
        bpy.ops.object.shade_smooth()
        box(f"Label{i}", (x - .10, 5.094, .70), (x + .10, 5.10, .765), cream, 1, bevel=.001)
        text(name, (x, 5.092, .732), .044, ink)
    picture("MachineCard", "machine", (-1.55, 5.42, 1.42), .34, .425, 0)
    box("CardPost", (-1.58, 5.44, .02), (-1.52, 5.49, 1.7), table, 1)

    # The desk
    dx, dy = 2.18, 5.35
    place("wooden_table_02", (dx, dy, .02), 90, 1.0)
    top = .822
    place("desk_lamp_arm_01", (dx + .20, dy + .42, top + .06), 200, .72)
    picture("DeskOrders", "orders", (dx - .10, dy - .02, top + .0025), .30, .212, -84, True)
    picture("DeskReceiptA", "receipt_a", (dx + .10, dy - .33, top + .002), .16, .21, -70, True)
    picture("DeskReceiptB", "receipt_b", (dx + .02, dy - .40, top + .004), .16, .21, -101, True)
    phones.desk_phone((dx + .21, dy - .03, top), -76)
    place("wooden_stool_01", (dx - .62, dy - .02, .02), 12)
    tin_box = plain("CardTin", (.08, .16, .15), .4, .4)
    for a, b in (((-.09, -.07, 0), (.09, .07, .004)), ((-.09, -.07, 0), (-.086, .07, .07)), ((.086, -.07, 0), (.09, .07, .07)), ((-.09, -.07, 0), (.09, -.066, .07)), ((-.09, .066, 0), (.09, .07, .07))):
        part = box("CardBox", a, b, tin_box, 1, bevel=.001)
        part.location, part.rotation_euler.z = (dx - .10, dy + .30, top), math.radians(-86)
    for i in range(14):
        card = box("GuestCard", (-.08, -.0008, .004), (.08, .0008, .092 + pick.uniform(-.004, .006)), plain("CardFace", (.80, .70, .50), .6), 1, bevel=0)
        offset = -.055 + i * .008
        card.location, card.rotation_euler = (dx - .10 + offset, dy + .30, top), (0, math.radians(0), math.radians(-86))
        card.rotation_euler.x = math.radians(-8)
    picture("Map", "map", (W - .12, 5.35, 1.62), 1.02, .72, -90)
    for y, z in ((4.87, 1.95), (5.83, 1.95)):
        cylinder(f"Pin{y}", (W - .13, y, z), .010, .01, plain("ValveRed", (.45, .035, .025), .4), "x", 12)

    # Crates of shells
    place("wooden_crate_02", (2.25, 6.62, .02), 4, 1.0)
    place("wooden_crate_01", (1.6, 6.72, .02), -8, 1.0)
    crate = kit.haven_material("wood_planks_dirt", (.95, .74, .50), 1.0)
    ox, oy = 2.3, 3.95
    ox0, ox1, oy0, oy1 = 2.0, 2.72, 3.72, 4.22
    for a, b in (((ox0, oy0, .03), (ox1, oy1, .05)), ((ox0, oy0, .05), (ox0 + .02, oy1, .48)), ((ox1 - .02, oy0, .05), (ox1, oy1, .48)), ((ox0, oy0, .05), (ox1, oy0 + .02, .48)), ((ox0, oy1 - .02, .05), (ox1, oy1, .48))):
        box("OpenCrate", a, b, crate, 1.0, bevel=.003)
    straw = plain("Straw", (.62, .46, .20), .9)
    for i in range(420):
        x, y, a = pick.uniform(ox0 + .05, ox1 - .05), pick.uniform(oy0 + .05, oy1 - .05), pick.uniform(0, 3.14)
        l = pick.uniform(.04, .10)
        bit = cylinder("StrawBit", (x, y, .37 + pick.uniform(-.02, .03)), .0014, l, straw, segments=5)
        bit.rotation_euler = (pick.uniform(1.2, 1.9), 0, a)
    box("StrawBed", (ox0 + .02, oy0 + .02, .05), (ox1 - .02, oy1 - .02, .355), straw, 1, bevel=0)
    for i in range(8):
        place("lambis_shell", (ox0 + .12 + i % 4 * .165, oy0 + .14 + i // 4 * .21, .37), pick.uniform(0, 360), 1.25)
    ink2 = plain("Stencil", (.05, .04, .035), .8)
    label = text("THEATRICAL", (ox0 - .003, (oy0 + oy1) / 2, .31), .062, ink2, "west")
    label = text("EQUIPMENT", (ox0 - .003, (oy0 + oy1) / 2, .22), .062, ink2, "west")

    # Speaking tube: a brass horn whose pipe goes straight down into the ground
    sx, sy = -2.72, 4.35
    tube("SpeakingPipe", [(sx, sy, -.02), (sx, sy, .8), (sx, sy, 1.22), (sx + .03, sy, 1.34), (sx + .12, sy, 1.38)], .024, brass, 8)
    horn = lathe("SpeakingHorn", (0, 0), [(.024, 0), (.028, .05), (.045, .09), (.080, .12), (.084, .122), (.078, .118), (.040, .085), (.020, .05)], brass, 40)
    horn.location, horn.rotation_euler = (sx + .12, sy, 1.38), (0, math.pi / 2, 0)
    lathe("SpeakingFoot", (sx, sy), [(.026, .05), (.06, .045), (.075, .03), (.075, .0)], iron, 32)
    box("SpeakingPost", (sx - .09, sy - .05, 0), (sx - .03, sy + .05, 1.55), table, 1)

    place("wooden_ladder", (-2.3, 3.55, .02), 14, .9)
    place("metal_toolbox", (-1.45, 3.55, .03), 20)
    place("cardboard_box_01", (-.75, 3.55, .03), 12)
    bulb = plain("Bulb", (1, .74, .42), .3, emission=26)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.034, location=(.1, 5.1, 2.38))
    bpy.context.active_object.data.materials.append(bulb)
    tube("BulbCord", [(.1, 5.1, 2.42), (.1, 5.1, 3.2)], .005, iron, 3)
    cylinder("BulbSocket", (.1, 5.1, 2.435), .018, .06, brass)
    light("BackBulb", "POINT", (.1, 5.1, 2.33), 130, (1, .72, .44), .035)
    light("DeskLamp", "SPOT", (dx + .02, dy + .12, 1.42), 26, (1, .74, .44), .05, target=(dx - .02, dy, .8)).data.spot_size = math.radians(98)
    light("BackCool", "AREA", (-1.6, 4.0, 2.3), 8, (.62, .70, 1.0), 1.2, target=(-1.4, 6, .8))
    light("MachineFill", "AREA", (-.4, 4.3, 2.2), 12, (1, .76, .52), .9, target=(-.6, 6.2, 1.1))


# ---------------------------------------------------------------------- OUTSIDE


def striped_tent():
    red, cream = kit.haven_material("rough_linen", (.44, .055, .05), 1.0), kit.haven_material("rough_linen", (.84, .72, .52), 1.0)
    sides, radius, wall, peak, sub = 16, 4.5, 2.55, 5.9, 6
    gold = plain("Gold", (.72, .46, .14), .35, .9)

    def corner(k):
        a = math.tau * (k + .5) / sides - math.pi / 2
        return Vector((radius * math.cos(a), radius * math.sin(a), 0))
    for k in range(sides):
        a, b = corner(k - 1), corner(k)
        for half in range(4):
            p, q = a.lerp(b, half / 4), a.lerp(b, (half + 1) / 4)
            material = red if (k * 4 + half) % 2 else cream
            if not (k == 0 and half in (1, 2)):
                drape(f"Side{k}{half}", (p.x, p.y), (q.x, q.y), wall, material, folds=1.2, depth=.018, tile=1.0)
            verts, faces, uvs = [], [], []
            for i in range(sub + 1):
                e = p.lerp(q, i / sub)
                for j in range(17):
                    t = j / 16
                    out = 1.055 * (1 - t) + .02
                    verts.append((e.x * out, e.y * out, wall - .03 + (peak - wall) * t ** 1.28 - .09 * math.sin(math.pi * t)))
                    uvs.append((i / sub * .4, t * 3))
            for i in range(sub):
                for j in range(16):
                    s = i * 17 + j
                    faces.append((s, s + 17, s + 18, s + 1))
            mesh_object(f"Roof{k}{half}", verts, faces, material, True, uvs)
            verts = []
            for i in range(9):
                e = p.lerp(q, i / 8) * 1.078
                verts += [(e.x, e.y, wall - .02), (e.x * 1.004, e.y * 1.004, wall - .16 - .15 * math.sin(math.pi * i / 8))]
            mesh_object(f"Valance{k}{half}", verts, [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) for i in range(8)], cream if material == red else red, True, [(i // 2 / 8, i % 2) for i in range(18)], .003)
        if k in (0, sides - 1):
            continue
        rope_foot = b * 1.52
        tube(f"Guy{k}", [(b.x * 1.05, b.y * 1.05, wall), (rope_foot.x, rope_foot.y, .02)], .009, plain("Rope", (.36, .28, .17), .9), 3)
        peg = cylinder(f"Peg{k}", (rope_foot.x, rope_foot.y, .07), .018, .22, plain("Peg", (.20, .12, .06), .8), segments=10)
    lathe("Finial", (0, 0), [(.11, peak - .12), (.07, peak), (.03, peak + .25), (.09, peak + .33), (.10, peak + .40), (.05, peak + .48), (.0, peak + .60)], gold, 24)
    # The way in: parted flaps with candlelight behind them
    front = -radius * math.cos(math.pi / sides)
    drape("DoorL", (-.44, front), (-.05, front + .10), wall, red, folds=4, depth=.03, gather=.30)
    drape("DoorR", (.44, front), (.05, front + .10), wall, red, folds=4, depth=.03, gather=.30, inward=-1)
    drape("DoorInner", (-.7, front + 1.5), (.7, front + 1.5), wall, kit.haven_material("velour_velvet", (.52, .055, .10), 1.0), folds=5)
    light("DoorGlow", "AREA", (0, front + .9, 1.9), 60, (1, .52, .22), .6, target=(0, front - 1.5, .5))
    light("TentInside", "POINT", (0, 0, 2.2), 150, (1, .55, .26), .5)
    for material in (red, cream):
        shader = next(n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        links, nodes = material.node_tree.links, material.node_tree.nodes
        output = next(n for n in nodes if n.type == "OUTPUT_MATERIAL")
        through, mix = nodes.new("ShaderNodeBsdfTranslucent"), nodes.new("ShaderNodeMixShader")
        links.new(shader.inputs["Base Color"].links[0].from_socket, through.inputs[0])
        mix.inputs[0].default_value = .32
        links.new(shader.outputs[0], mix.inputs[1])
        links.new(through.outputs[0], mix.inputs[2])
        links.new(mix.outputs[0], output.inputs["Surface"])
    return front


def conifer(name, height, seed):
    """A dark spruce made of drooping, ragged boughs."""
    chance = random.Random(seed)
    verts, faces = [], []
    count = int(height * 75)
    for i in range(count):
        t = (i / count) ** .9
        z = height * (.07 + .93 * t)
        reach = height * .20 * (1 - t) ** .85 * chance.uniform(.65, 1.1) + .10
        a = i * 2.39996 + chance.uniform(-.3, .3)
        out, side = Vector((math.cos(a), math.sin(a), 0)), Vector((-math.sin(a), math.cos(a), 0))
        steps = 5
        base = len(verts)
        for s in range(steps + 1):
            q = s / steps
            droop = -.42 * reach * q ** 1.6 + .08 * reach * math.sin(q * 3)
            width = reach * .30 * (1 - q) ** .7 * (1 if s % 2 else .62) + .01
            centre = Vector((0, 0, z + droop)) + out * reach * q
            for w in (-1, 1):
                p = centre + side * width * w + Vector((0, 0, -.22 * width))
                verts.append(tuple(p))
            verts.append(tuple(centre + Vector((0, 0, .05 * reach))))
        for s in range(steps):
            b = base + s * 3
            faces += [(b, b + 3, b + 5, b + 2), (b + 2, b + 5, b + 4, b + 1)]
    needles = plain("Needles", (.018, .040, .024), .85)
    return mesh_object(name, verts, faces, needles, False)


def field():
    grass = kit.haven_material("sparse_grass", (.62, .80, .42), .9)
    steps, size = 90, 90
    verts, uvs = [], []
    for i in range(steps + 1):
        for j in range(steps + 1):
            x, y = (i / steps - .5) * size, (j / steps - .5) * size
            r = math.hypot(x, y)
            z = max(0, r - 11) ** 1.3 * .012 * (1 + .5 * math.sin(x * .13 + 1) * math.cos(y * .11)) if r > 11 else 0
            verts.append((x, y, z - .004))
            uvs.append((x / 2.4, y / 2.4))
    mesh_object("Field", verts, [(i * (steps + 1) + j, (i + 1) * (steps + 1) + j, (i + 1) * (steps + 1) + j + 1, i * (steps + 1) + j + 1) for i in range(steps) for j in range(steps)], grass, True, uvs)
    front = striped_tent()
    # A trodden path to the door
    verts, uvs, count = [], [], 40
    for i in range(count + 1):
        y = front + .2 - i * .42
        c, w = .25 * math.sin(i * .16), .62 + .10 * math.sin(i * .9)
        verts += [(c - w, y, .004), (c + w, y, .004)]
        uvs += [(0, y / 2), (.7, y / 2)]
    mesh_object("Path", verts, [(2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(count)], kit.haven_material("grass_path_2", (.60, .50, .38), .8), True, uvs)

    # Tufts of tall grass, thinner on the path
    blade = plain("Blade", (.075, .115, .035), .7)
    tufts = []
    for kind in range(5):
        verts, faces = [], []
        for _ in range(46):
            a, r, lean = pick.uniform(0, math.tau), .15 * pick.random() ** .6, pick.uniform(.12, .62)
            x, y, tall, wide = r * math.cos(a), r * math.sin(a), pick.uniform(.14, .36), pick.uniform(.0025, .005)
            face = a + pick.uniform(-1, 1)
            base = len(verts)
            for s in range(4):
                q = s / 3
                px, py = x + math.cos(face) * lean * tall * q * q, y + math.sin(face) * lean * tall * q * q
                w = wide * (1 - q * .92)
                verts += [(px - math.sin(face) * w, py + math.cos(face) * w, tall * q), (px + math.sin(face) * w, py - math.cos(face) * w, tall * q)]
            faces += [(base + 2 * s, base + 2 * s + 1, base + 2 * s + 3, base + 2 * s + 2) for s in range(3)]
        source = mesh_object(f"TuftSource{kind}", verts, faces, blade)
        source.location.z = -40
        tufts.append(source.data)
    placed = 0
    while placed < 15000:
        a, r = pick.uniform(0, math.tau), 1.0 + 24 * pick.random() ** .75
        x, y = r * math.cos(a), r * math.sin(a) - 5
        near = min(math.hypot(x - e[0], y - e[1]) for e in OUTSIDE.values())
        worn = abs(x - .1) < .85 and y < front or abs(x - 1.3) < .75 and abs(y + 5.8) < .6
        if math.hypot(x, y) < 4.62 or near < .7 or abs(x - 5.3) < .62 and abs(y + 8.4) < .62 or worn and pick.random() < .96:
            continue
        clone = bpy.data.objects.new("Tuft", pick.choice(tufts))
        clone.location, clone.rotation_euler = (x, y, -.01), (0, 0, pick.uniform(0, math.tau))
        s = pick.uniform(.45, 1.05) * (1.35 if math.hypot(x, y + 5) > 11 else .8)
        clone.scale = (s * 1.25, s * 1.25, s)
        bpy.context.collection.objects.link(clone)
        placed += 1
    trees = [conifer(f"Tree{i}", h, i) for i, h in enumerate((9, 12, 15, 11))]
    for tree in trees:
        tree.location.z = -60
    for i in range(170):
        a = pick.uniform(0, math.tau)
        r = pick.uniform(17, 38)
        source = pick.choice(trees)
        clone = bpy.data.objects.new("Spruce", source.data)
        clone.location, clone.rotation_euler.z = (r * math.cos(a), r * math.sin(a), max(0, r - 11) ** 1.3 * .010 - .2), pick.uniform(0, 6)
        clone.scale = [pick.uniform(.7, 1.25)] * 3
        bpy.context.collection.objects.link(clone)

    timber = kit.haven_material("wood_planks_dirt", (.62, .56, .48), 1.0)
    # The painted sign on its easel
    sx, sy = -1.95, -5.9
    turn = Matrix.Translation((sx, sy, 0)) @ Matrix.Rotation(math.radians(33), 4, "Z")
    parts = [picture("Sign", "sign", (0, -.036, 1.05), .92, 1.2, rough=.45), box("SignBoard", (-.49, -.03, .42), (.49, .01, 1.68), timber, 1.2)]
    parts += [box(f"SignLeg{x}", (x - .03, .0, 0), (x + .03, .05, 1.78), timber, 1) for x in (-.40, .40)]
    for part in parts:
        part.matrix_world = turn @ Matrix.Translation(part.location)
    light("SignLamp", "SPOT", (sx + .62, sy - .85, 2.0), 55, (1, .78, .50), .05, target=(sx, sy, 1.05)).data.spot_size = math.radians(58)
    # The owner's sign, further off
    fx, fy = -4.6, -7.4
    turn = Matrix.Translation((fx, fy, 0)) @ Matrix.Rotation(math.radians(74), 4, "Z")
    for part in [picture("Sale", "sale", (0, -.036, .92), .84, .58), box("SaleBoard", (-.44, -.03, .61), (.44, -.005, 1.23), timber, 1), box("SalePost", (-.04, -.005, 0), (.04, .06, 1.3), timber, 1)]:
        part.matrix_world = turn @ Matrix.Translation(part.location)
    light("SaleLight", "AREA", (fx + 1.0, fy - .6, 1.9), 16, (1, .80, .56), .3, target=(fx, fy, .9))

    # Strings of coloured bulbs
    poles = [(-3.4, -9.4), (-2.6, -6.6), (2.55, -6.9), (3.5, -9.6), (-6.2, -5.0), (6.3, -3.2)]
    for x, y in poles:
        cylinder(f"LightPole{x}", (x, y, 1.65), .045, 3.3, timber)
    colours = ((1, .62, .24), (1, .16, .09), (.22, .75, .55), (1, .70, .30), (.30, .42, 1.0))
    iron = plain("Iron", (.05, .048, .045), .5, .8)
    for index, (a, b) in enumerate((((-3.4, -9.4, 3.2), (-2.6, -6.6, 3.2)), ((-2.6, -6.6, 3.2), (-.75, front - .3, 2.65)), ((3.5, -9.6, 3.2), (2.55, -6.9, 3.2)), ((2.55, -6.9, 3.2), (.75, front - .3, 2.65)), ((-6.2, -5.0, 3.2), (-2.6, -6.6, 3.2)), ((2.55, -6.9, 3.2), (6.3, -3.2, 3.2)))):
        a, b = Vector(a), Vector(b)
        points = [a.lerp(b, i / 12) - Vector((0, 0, .42 * math.sin(math.pi * i / 12))) for i in range(13)]
        tube(f"Festoon{index}", points, .007, iron, 3)
        for i in range(1, 12):
            colour = colours[(i + index) % 5]
            p = points[i] - Vector((0, 0, .055))
            bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, radius=.034, location=p)
            bpy.context.active_object.data.materials.append(plain(f"Bulb{colour}", colour, .3, emission=16))
            bpy.ops.object.shade_smooth()
            if i % 3 == 1:
                light("Festoon", "POINT", p, 3.4, colour, .05)

    # The generator, its power cord, and the hose that has no business being there
    gx, gy = 5.6, -2.75
    for obj in place("portable_generator", (gx, gy, 0), -40, 1.25):
        for slot in obj.material_slots:
            nodes, links = slot.material.node_tree.nodes, slot.material.node_tree.links
            shader = next((n for n in nodes if n.type == "BSDF_PRINCIPLED"), None)
            if shader and shader.inputs["Base Color"].is_linked and not slot.material.get("aged"):
                slot.material["aged"] = True
                mix = nodes.new("ShaderNodeMix")
                mix.data_type, mix.blend_type = "RGBA", "MULTIPLY"
                mix.inputs[0].default_value = 1
                links.new(shader.inputs["Base Color"].links[0].from_socket, mix.inputs[6])
                mix.inputs[7].default_value = (.16, .30, .34, 1)
                links.new(mix.outputs[2], shader.inputs["Base Color"])
    place("old_military_compressor", (gx + 1.15, gy + .75, 0), 60, .72)
    rubber = plain("Rubber", (.030, .030, .032), .55)
    red_hose = plain("RedHose", (.30, .045, .03), .5)
    tube("Hose", [(gx + .8, gy + .60, .30), (gx + .3, gy + .35, .06), (gx - .3, gy - .75, .035), (gx - 1.0, gy - .55, .035), (gx - 1.35, gy + .05, .035), (gx - 1.75, gy + .55, .035), (gx - 2.4, gy + 1.0, .035)], .034, red_hose, 8)
    tube("Cord", [(gx - .2, gy - .2, .25), (gx - .5, gy - .4, .02), (gx - .4, gy - 1.5, .015), (gx - 1.6, gy - 2.6, .015), (2.6, -6.8, .02), (2.56, -6.88, 1.5), (2.56, -6.88, 3.2)], .010, rubber, 4)
    place("vintage_flashlight", (gx - .9, gy - 1.05, .06), 40)
    phones.booth((5.3, -8.4, 0), -90)
    place("wooden_crate_02", (3.7, -7.35, 0), 28)
    place("wooden_lantern_01", (3.65, -7.3, .45), 10)
    light("CrateLantern", "POINT", (3.65, -7.3, .72), 5, (1, .58, .26), .04)
    light("GeneratorLamp", "AREA", (gx - .5, gy - 1.6, 2.5), 20, (1, .74, .44), .4, target=(gx - .6, gy, .2))
    light("PathWarm", "AREA", (.6, -8.8, 3.6), 60, (1, .70, .44), 1.6, target=(.9, -5.6, .9))

    kit.sky("rogland_moonlit_night", .70, 150, (.66, .80, 1.18))
    light("Moon", "SUN", (0, 0, 20), 1.1, (.60, .74, 1.0), .009, target=(9, 7, 0))


# ---------------------------------------------------------------------- CLOSE-UPS


PAPERS = {"note": (("note", 0, 0, .19, .111, -3),), "orders": (("orders", 0, 0, .30, .212, -2),),
          "receipt": (("receipt_a", -.088, .004, .160, .210, 5), ("receipt_b", .092, -.004, .160, .210, -4)), "map": (("map", 0, 0, .46, .325, 0),),
          "machine": (("machine", 0, 0, .20, .25, 2),), "sale": (("sale", 0, 0, .34, .235, 0),)}


def papers(names):
    wood = kit.haven_material("wood_table_001", (.62, .40, .24), .9)
    box("Desk", (-1, -.8, -.05), (1, .8, 0), wood, 1.2, "x", 0)
    props = []
    for i in range(3):
        props.append(place("lambis_shell", (.27 - i * .03, .10 - i * .055, 0), 40 + i * 70, 1.0))
    place("magnifying_glass_01", (-.36, -.02, .012), 0, .8)
    light("Lamp", "AREA", (-.42, .55, .75), 7.5, (1, .78, .50), .22, target=(0, 0, 0))
    light("Fill", "AREA", (.6, -.5, .9), 2.2, (.66, .74, 1.0), .8, target=(0, 0, 0))
    kit.sky("lake_pier", .04)
    kit.cycles(128)
    target = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms")
    for name in names or PAPERS:
        sheets = []
        for index, (page, x, y, w, h, turn) in enumerate(PAPERS[name]):
            sheets.append(picture(f"Page{index}", page, (x, y, .0012 + index * .0006), w, h, turn, True))
        width = max(abs(s[1]) + s[3] / 2 for s in PAPERS[name]) * 2
        height = max(s[4] for s in PAPERS[name])
        need = max(width * 1.12, height * 1.12 * 1.6)
        kit.camera((0, -need * .12, need * .95), (0, 0, 0), 36 * .95)
        for group in props:
            for obj in group:
                obj.hide_render = obj.hide_render or name in ("map", "sale", "note", "machine", "tunes", "signals", "ways", "wages", "letter")
        kit.render(os.path.join(target, f"close_{name}.png"), 1920, 1200)
        for sheet in sheets:
            sheet.hide_render = True


def finish_lights():
    for obj in bpy.data.objects:
        if obj.type == "LIGHT":
            obj.visible_camera = False
            if obj.data.type == "AREA":
                obj.visible_glossy = False


def main():
    global phones
    import phones
    args = sys.argv[sys.argv.index("--") + 1:]
    mode, wanted = args[0], args[1:]
    if mode == "papers":
        kit.reset()
        papers(wanted)
        print("ROOM_OK", mode)
        return
    shots = {"parlor_n": (INSIDE["parlor"], (0, 3, 1.1)), "parlor_w": ((1.6, -.6, 1.55), (-3, 1.0, 1.2)), "parlor_e": ((-1.5, -1.6, 1.55), (3, .8, 1.1)),
             "table_n": (INSIDE["table"], (0, 2.6, 1.05)), "back_n": (INSIDE["back"], (-.7, 7, 1.0)), "back_e": ((-.6, 5.0, 1.55), (3, 5.1, .95)), "back_w": ((1.2, 4.9, 1.55), (-3, 4.6, 1.0))}
    outside = {"field_n": (OUTSIDE["field"], (.2, 0, 1.9)), "field_w": (OUTSIDE["field"], (-5, -7, 1.2)), "generator": (OUTSIDE["generator"], (5.0, -2, .9))}
    for name, places, views in (("inside", INSIDE, shots), ("outside", OUTSIDE, outside)):
        places = {k: v for k, v in places.items() if not wanted or k in wanted or name in wanted}
        if not places:
            continue
        kit.reset()
        if name == "inside":
            parlor()
            parlor_lights()
            back_room()
            kit.sky("rogland_moonlit_night", .02)
        else:
            field()
        finish_lights()
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(kit.WORK, f"room_tent_{name}.blend"))
        if mode == "phones":
            if name == "inside":
                phones.close_up("phone_desk", (1.92, 5.14, 1.24), (2.38, 5.32, .88), 30)
            else:
                phones.close_up("phone_field", (4.30, -8.52, 1.52), (5.7, -8.40, 1.42), 32)
        elif mode == "preview":
            kit.cycles(56)
            for shot, (eye, look) in views.items():
                kit.camera(eye, look, 19)
                kit.render(os.path.join(kit.WORK, "previews", f"tent_{shot}.png"), 960, 540)
        else:
            final = mode == "pano"
            kit.cycles(80 if final else 40)
            for key, eye in places.items():
                kit.camera(eye, panorama=True)
                kit.render(os.path.join(kit.WORK, "final" if final else "draft", f"tent_{key}.png"), 8192 if final else 2048, 4096 if final else 1024)
    print("ROOM_OK", mode)


if __name__ == "__main__":
    main()
