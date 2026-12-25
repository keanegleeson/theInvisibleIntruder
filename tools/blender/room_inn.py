"""The Mountaintop Inn: its porch, its shut-up lobby, the signal tower, and the old fort it leans against.

blender -b --python tools/blender/room_inn.py -- preview | draft | pano | phones | papers [names...]
Every set is built around its own origin. The inn faces south, down the valley, and the fort stands to the east.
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
from room_tent import conifer, finish_lights, lathe, mesh_object, picture, tube

SETS = {"porch": {"porch": (.3, -1.75, 1.58)}, "dawn": {"porch2": (.3, -1.75, 1.58)}, "lobby": {"lobby": (0, 3.0, 1.55)}, "tower": {"tower": (0, -.35, 1.55)},
        "court": {"court": (0, -1.2, 1.55)}, "cells": {"cells": (0, 1.3, 1.55)}}
pick = random.Random(47)


def sheeted(x, y, w, d, h, turn=0.0, back=0.0):
    """A piece of furniture under a dust sheet. back lifts the rear edge, as over a sofa."""
    linen = kit.haven_material("rough_linen", (.92, .90, .86), 1.0)
    rings, segments, verts, uvs = 16, 120, [], []
    seed = pick.uniform(0, 9)
    for r in range(rings + 1):
        t = r / rings
        for i in range(segments):
            a = math.tau * i / segments
            c, s = math.cos(a), math.sin(a)
            px, py = math.copysign(abs(c) ** .42, c), math.copysign(abs(s) ** .42, s)
            if t < .4:
                q = t / .4
                x0, y0, z = px * w / 2 * q, py * d / 2 * q, h - .05 * q ** 6 + .012 * math.sin(px * q * 5 + seed) * math.cos(py * q * 4)
            else:
                q = (t - .4) / .6
                fold = q * (.035 * math.sin(a * 15 + seed) + .025 * math.sin(a * 27 + 2 * seed))
                x0, y0, z = px * (w / 2 + .012 + .05 * q + fold), py * (d / 2 + .012 + .05 * q + fold), (h - .05) * (1 - q) + .006
            lift = back * max(0, min(1, (y0 / (d / 2) - .15) / .35)) * (1 - max(0, (t - .4) / .6))
            verts.append((x0, y0, z + lift))
            uvs.append((x0 + (z if abs(px) > .9 else 0), y0 + (z if abs(py) > .9 else 0)))
    faces = [(r * segments + i, r * segments + (i + 1) % segments, (r + 1) * segments + (i + 1) % segments, (r + 1) * segments + i) for r in range(rings) for i in range(segments)]
    obj = mesh_object("DustSheet", verts, faces, linen, True, uvs)
    obj.location, obj.rotation_euler.z = (x, y, 0), math.radians(turn)
    return obj


def walkie(x, y, z, turn=0.0):
    """A hand-held radio, standing up with its aerial out."""
    green, steel, dark = plain("RadioGreen", (.075, .085, .045), .45), plain("RadioSteel", (.60, .58, .54), .25, 1), plain("RadioBlack", (.012, .012, .012), .35)
    parts = [box("Radio", (-.042, -.026, 0), (.042, .026, .215), green, 1, bevel=.006), box("RadioGrille", (-.032, -.0285, .115), (.032, -.025, .185), dark, 1, bevel=.002)]
    parts += [box("RadioSlot", (-.028, -.0295, .122 + i * .010), (.028, -.0280, .125 + i * .010), steel, 1, bevel=0) for i in range(6)]
    parts += [box("RadioKey", (.041, -.012, .10), (.048, .012, .15), dark, 1, bevel=.002), cylinder("RadioKnob", (-.022, -.030, .075), .010, .010, steel, "y", 20), cylinder("RadioLamp", (.022, -.028, .075), .005, .006, plain("RadioRed", (1, .06, .03), .3, emission=9), "y", 16)]
    parts += [cylinder("RadioAerial", (.026, .008, .44), .0024, .45, steel, segments=10), cylinder("RadioTip", (.026, .008, .667), .0045, .010, steel, segments=12)]
    turned = Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(turn), 4, "Z")
    bpy.context.view_layer.update()
    for part in parts:
        part.matrix_world = turned @ part.matrix_world


def moose(x, y, z):
    """A mounted moose on a west wall: long face, drooping nose, dewlap and palmate antlers. Faces +X."""
    hide, horn, dark = kit.haven_material("dirty_carpet", (.17, .095, .060), 1.0), kit.haven_material("wood_table_001", (.95, .72, .48), 1.2), plain("MooseEye", (.012, .008, .006), .06)
    oak = kit.haven_material("wood_table_001", (.34, .19, .11), 1.0)
    plaque = cylinder("Plaque", (x + .02, y, z - .04), .36, .05, oak, "x", 48)
    plaque.scale.x = 1.25

    def loft(name, rings, material):
        verts, faces, n = [], [], 32
        for (cx, cz), ry, rz, lean in rings:
            for i in range(n):
                a = math.tau * i / n
                u = rz * math.sin(a)
                verts.append((x + cx - u * math.sin(lean), y + ry * math.cos(a), z + cz + u * math.cos(lean)))
        for r in range(len(rings) - 1):
            faces += [(r * n + i, r * n + (i + 1) % n, (r + 1) * n + (i + 1) % n, (r + 1) * n + i) for i in range(n)]
        faces += [tuple(range(n))[::-1], tuple(range((len(rings) - 1) * n, len(rings) * n))]
        obj = mesh_object(name, verts, faces, material)
        layer = obj.data.uv_layers.new(name="UVMap")
        for loop in obj.data.loops:
            co = obj.data.vertices[loop.vertex_index].co
            layer.data[loop.index].uv = ((co.x + co.y) * 1.3, (co.z + co.y * .3) * 1.3)
        return obj
    loft("MooseNeck", [((.02, -.12), .22, .30, 0), ((.14, -.05), .19, .27, .15), ((.28, .06), .155, .22, .35), ((.38, .12), .13, .17, .5)], hide)
    loft("MooseHead", [((.26, .16), .09, .10, .2), ((.34, .15), .125, .145, .5), ((.45, .07), .118, .135, .8), ((.56, -.05), .092, .108, .9), ((.66, -.17), .082, .098, .9), ((.75, -.28), .096, .112, .8), ((.82, -.37), .098, .105, .6), ((.86, -.43), .07, .07, .5), ((.875, -.455), .03, .03, .5)], hide)
    loft("MooseBell", [((.36, -.08), .035, .05, 0), ((.37, -.20), .03, .035, 1.4), ((.375, -.33), .012, .015, 1.5)], hide)
    for side in (-1, 1):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=.022, location=(x + .47, y + side * .108, z + .125))
        bpy.context.active_object.data.materials.append(dark)
        nostril = lathe("Nostril", (0, 0), [(.0, .0), (.022, .0), (.026, .006), (.018, .012)], dark, 20, .6)
        nostril.location, nostril.rotation_euler = (x + .845, y + side * .075, z - .36), (side * math.radians(-65), math.radians(20), 0)
        ear = lathe("MooseEar", (0, 0), [(.0, .0), (.030, .03), (.042, .09), (.030, .15), (.0, .20)], hide, 20, .45)
        ear.location, ear.rotation_euler = (x + .27, y + side * .10, z + .22), (side * math.radians(-62), 0, side * .3)
        # A palmate antler: a stem that opens into a scooped hand with points along its edge
        outline = [(.0, -.03), (.10, -.02), (.18, .04), (.24, .0), (.28, -.10), (.33, -.03), (.37, .02), (.45, -.02), (.47, .06), (.58, .06), (.54, .14), (.66, .20), (.56, .23), (.66, .34), (.53, .32), (.58, .46), (.46, .37), (.45, .50), (.38, .38), (.30, .44), (.28, .30), (.20, .18), (.10, .06), (.0, .04)]
        verts = [(x + .30 + .10 * math.sin(u * 3) - v * .12, y + side * (.09 + u * 1.02), z + .24 + v * .78 + .16 * u * u) for u, v in outline]
        blade = mesh_object("Antler", verts, [tuple(range(len(verts)))], horn, False, [(u, v) for u, v in outline], .03)
        blade.modifiers.new("Round", "BEVEL").width = .008


def fresnel(x, y, z, size, turn=0.0, glow=1.0):
    """A lighthouse lens: a bull's eye with rings of prism glass around it, in a brass frame. Faces -Y."""
    glass, brass = plain("LensGlass", (.86, .96, .93), .02, transmission=1.0), plain("Brass", (.72, .48, .18), .26, 1)
    before = set(bpy.data.objects)

    def ring(name, r0, r1, depth, material):
        profile = [(r0, 0), (r0, .006), (r0 + (r1 - r0) * .45, depth), (r1 - .003, .012), (r1, 0)]
        return lathe(name, (0, 0), profile, material, 80)
    lathe("BullsEye", (0, 0), [(.0, .040), (size * .10, .036), (size * .18, .022), (size * .22, .004), (size * .22, 0), (.0, 0)], glass, 80)
    for i in range(6):
        ring("Prism", size * (.235 + i * .115), size * (.340 + i * .115), .034, glass)
    lathe("LensRim", (0, 0), [(size * .93, -.03), (size * 1.02, -.03), (size * 1.02, .035), (size * .93, .035), (size * .93, -.03)], brass, 80)
    for i in range(4):
        a = i * math.pi / 2 + math.pi / 4
        bar = box("LensBar", (size * .22, -.004, -.012), (size * .95, .004, .004), brass, 1, bevel=.001)
        bar.rotation_euler.z = a
    disc = cylinder("LensFire", (0, 0, -.05), size * .20, .004, plain(f"LensFire{glow}", (1, .78, .42), .3, emission=7 * glow), segments=48)
    haze = cylinder("LensHaze", (0, 0, -.07), size * .92, .004, plain(f"LensHaze{glow}", (1, .66, .30), .5, emission=.55 * glow), segments=64)
    del disc, haze
    matrix = Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Rotation(math.radians(90), 4, "X")
    bpy.context.view_layer.update()
    for obj in set(bpy.data.objects) - before:
        obj.matrix_world = matrix @ obj.matrix_world


def bulb(x, y, z, r=.03, colour=(1, .66, .34), strength=22):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=18, ring_count=12, radius=r, location=(x, y, z))
    bpy.context.active_object.data.materials.append(plain(f"Bulb{colour}{strength}", colour, .3, emission=strength))
    bpy.context.active_object.visible_shadow = False


# ---------------------------------------------------------------------- THE PORCH


def wrap(obj, cx, cy, radius, tile):
    """Lays a surface around an upright round tower."""
    layer = obj.data.uv_layers.active or obj.data.uv_layers.new(name="UVMap")
    for polygon in obj.data.polygons:
        points = [obj.data.vertices[obj.data.loops[l].vertex_index].co for l in polygon.loop_indices]
        angles = [math.atan2(p.y - cy, p.x - cx) for p in points]
        for l, a, p in zip(polygon.loop_indices, angles, points):
            if max(angles) - min(angles) > 3 and a < 0:
                a += math.tau
            layer.data[l].uv = (a * radius / tile, p.z / tile)


def valley(x, y):
    """The slope below the porch, a lake in the bottom, and hills on the far side."""
    south = max(0, -y - 4)
    drop = -.75 - 34 * (1 - math.exp(-(south / 46) ** 1.5))
    far = max(0, south - 170)
    sides = max(0, abs(x) - 10 - south * .55)
    return drop + min(30, sides ** 1.12 * .34) + 46 * (1 - math.exp(-(far / 95) ** 1.6)) * (.75 + .25 * math.sin(x * .021 + 1) + .12 * math.sin(x * .06)) + .5 * math.sin(x * .31) * math.cos(y * .27) * min(1, south / 14)


def grounds(dawn):
    earth = kit.haven_material("sparse_grass", (.50, .62, .40), .9)
    xs = [math.copysign((abs(i) / 55) ** 2.1 * 330, i) for i in range(-55, 56)]
    ys = [30 - 34 * i / 14 for i in range(14)] + [-4 - (i / 70) ** 2.0 * 420 for i in range(71)]
    verts = [(x, y, valley(x, y) if y < -4 else -.75 + max(0, abs(x) - 26) * .22) for x in xs for y in ys]
    n = len(ys)
    faces = [(i * n + j, i * n + j + 1, (i + 1) * n + j + 1, (i + 1) * n + j) for i in range(len(xs) - 1) for j in range(n - 1)]
    slope = mesh_object("Slope", verts, faces, earth, True, [(v[0] / 2.6, v[1] / 2.6) for v in verts])
    slope.data.materials.append(plain("ForestFloor", (.016, .024, .015), 1.0))
    for polygon in slope.data.polygons:
        polygon.material_index = 1 if polygon.center.y < -34 or abs(polygon.center.x) > 40 else 0
    water = plain("LakeWater", (.012, .020, .030) if not dawn else (.05, .06, .075), .06)
    mesh_object("Lake", [(-190, -92, -33.6), (190, -92, -33.6), (190, -215, -33.6), (-190, -215, -33.6)], [(0, 1, 2, 3)], water, False)
    trees = [conifer(f"InnTree{i}", h, i + 40) for i, h in enumerate((9, 12, 15))]
    for tree in trees:
        tree.location.z = -90
    placed = 0
    while placed < 5200:
        t = pick.random() ** .75
        x, y = pick.uniform(-1, 1) * (16 + 230 * t), -8 - 300 * t ** 1.5
        z = valley(x, y)
        if z < -33 or -13 < x < 14 and y > -40 and pick.random() < .985 or abs(x) < 7 and y > -30:
            continue
        clone = bpy.data.objects.new("Fir", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z = (x, y, z - .3), pick.uniform(0, 6)
        clone.scale = [pick.uniform(.55, 1.0)] * 3
        bpy.context.collection.objects.link(clone)
        placed += 1
    for x, y in ((-9.5, -6), (-12, -2), (-14, 4), (-10.5, -11), (17, -9), (20, -4), (15, -14), (-17, -8), (-8.5, 12), (24, 2)):
        clone = bpy.data.objects.new("Fir", pick.choice(trees).data)
        clone.location, clone.rotation_euler.z, clone.scale = (x, y, valley(x, y) - .2 if y < -4 else -.9), pick.uniform(0, 6), [pick.uniform(.8, 1.15)] * 3
        bpy.context.collection.objects.link(clone)
    # The barn's strings of bulbs, far down on the right, and the other four places as sparks of light
    bx, by = -46, -118
    for i in range(12):
        x, y = bx + i * 1.5 - 9, by - abs(i - 6) * .5
        bulb(x, y, valley(x, y) + 5.5 + .9 * abs(i - 5.5) / 5.5, .22, (1, .62, .28), 60)
    for x, y in ((40, -88), (76, -150)):
        bulb(x, y, valley(x, y) + 5, .24, (1, .66, .34), 45)
    if dawn:
        # The house somebody signals from. The game draws the lamp itself, so that it can flash.
        x, y = 22, -214
        z = max(-33, valley(x, y)) + 9
        box("LakeHouse", (x - 6, y - 7, z - 8), (x + 7, y - 1.5, z + 1.5), plain("LakeHouse", (.03, .028, .03), .9), 1, bevel=0)


def inn_front(dawn):
    boards = kit.haven_material("dark_wooden_planks", (.62, .46, .34), 1.0)
    trim = kit.haven_material("white_planks_clean", (.60, .56, .48), 1.0)
    deck = kit.haven_material("wood_floor_deck", (.54, .56, .50), 1.0)
    shingle = kit.haven_material("roof_slates_02", (.34, .30, .28), 1.0)
    stone, slate = kit.haven_material("stone_wall_04", (.80, .78, .76), .9), kit.haven_material("old_stone_wall", (.66, .62, .58), 1.0)
    black, brass = plain("Iron", (.05, .048, .045), .5, .8), plain("Brass", (.72, .48, .18), .28, 1)
    # Deck, posts, railing and steps
    box("Deck", (-5.6, -3.5, -.10), (5.6, 0, 0), deck, 1.8, "x", 0)
    box("DeckEdge", (-5.6, -3.56, -.75), (5.6, -3.5, .0), boards, 1.6, "x")
    posts = (-5.4, -2.75, -.95, 1.25, 3.05, 5.4)
    for x in posts:
        box("PorchPost", (x - .065, -3.44, 0), (x + .065, -3.31, 2.75), trim, 1.2, "z", .01)
    box("PorchBeam", (-5.6, -3.47, 2.70), (5.6, -3.28, 2.92), trim, 1.6, "x")
    for a, b in ((-5.4, -.95), (1.25, 5.4)):
        for z in (.18, .95):
            box("Rail", (a, -3.40, z), (b, -3.34, z + .07), trim, 1.6, "x", .008)
        for i in range(int((b - a) / .14)):
            x = a + .10 + i * .14
            box("Baluster", (x - .016, -3.386, .25), (x + .016, -3.354, .95), trim, 1, "z", .003)
    for i in range(4):
        box("Step", (-.85, -3.56 - (i + 1) * .3, -.19 * (i + 1) - .05), (1.15, -3.56 - i * .3, -.19 * (i + 1)), deck, 1.6, "x")
    box("PorchCeiling", (-5.8, -3.7, 2.92), (5.8, .1, 2.96), boards, 1.8, "x", 0)
    mesh_object("PorchRoof", [(-6, -4.0, 2.88), (6, -4.0, 2.88), (6, .2, 4.0), (-6, .2, 4.0)], [(0, 1, 2, 3)], shingle, False, [(0, 0), (6, 0), (6, 2.2), (0, 2.2)], .05)
    # The front wall: a door with a sign, and shuttered windows
    kit.wall("Front", "y", .08, (-6, 6), 7.4, .16, boards, ((-.62, .62, 0, 2.25), (-3.6, -2.2, .85, 2.25), (2.2, 3.6, .85, 2.25)), 1.7, "x")
    box("InnBody", (-6, .2, -.7), (6, 9, 7.4), boards, 2, "x", 0)
    mesh_object("InnRoof", [(-6.6, -.7, 7.2), (6.6, -.7, 7.2), (6.6, 4.6, 10.4), (-6.6, 4.6, 10.4), (6.6, 9.8, 7.2), (-6.6, 9.8, 7.2)], [(0, 1, 2, 3), (3, 2, 4, 5)], shingle, False, [(0, 0), (7, 0), (7, 3), (0, 3), (7, 6), (0, 6)], .08)
    oak = kit.haven_material("wood_table_001", (.40, .20, .12), 1.0)
    box("InnDoor", (-.55, -.005, .02), (.55, .05, 2.2), oak, 1.2, "z")
    for z0, z1 in ((.2, .95), (1.1, 1.98)):
        for x0, x1 in ((-.45, -.05), (.05, .45)):
            box("DoorPanel", (x0, -.03, z0), (x1, .0, z1), oak, 1, "z", .014)
    for a, b in (((-.72, -.04, 0), (-.55, .06, 2.36)), ((.55, -.04, 0), (.72, .06, 2.36)), ((-.78, -.06, 2.2), (.78, .06, 2.40))):
        box("DoorTrim", a, b, trim, 1.2)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.032, location=(.46, -.075, 1.02))
    bpy.context.active_object.data.materials.append(brass)
    lathe("DoorPlate", (.46, -.03), [(.0, 1.0), (.03, 1.0), (.03, 1.04), (.0, 1.04)], brass, 24)
    picture("InnSign", "inn_sign", (0, -.075, 2.63), 1.55, .465)
    picture("Closed", "inn_closed", (.0, -.045, 1.55), .42, .267, -2)
    for wx in (-2.9, 2.9):
        for side in (-1, 1):
            x0 = wx + (side - 1) / 2 * .70
            box("Shutter", (x0 + .01, -.05, .86), (x0 + .69, -.01, 2.24), kit.haven_material("wood_peeling_paint_weathered", (.12, .24, .20), 1.0), 1.3, "z")
            for k in range(13):
                slat = box("Slat", (-.27, -.012, -.030), (.27, .008, .030), kit.haven_material("wood_peeling_paint_weathered", (.12, .24, .20), 1.0), 1.3, "x", .002)
                slat.location, slat.rotation_euler.x = (x0 + .35, -.058, .98 + k * .095), math.radians(28)
        box("WindowTrim", (wx - .85, -.05, .72), (wx + .85, .04, .85), trim, 1.2, "x")
        box("WindowTrim", (wx - .85, -.05, 2.25), (wx + .85, .04, 2.38), trim, 1.2, "x")
        for ux in (wx - .7, wx + .7):
            box("Upstairs", (ux - .42, -.03, 4.6), (ux + .42, .03, 6.0), plain("DarkGlass", (.01, .012, .016), .08), 1)
    place("Rockingchair_01", (3.15, -1.15, -.1), 28)
    place("Rockingchair_01", (4.25, -1.35, -.1), 4)
    place("side_table_01", (3.75, -.55, 0), 0, .95)
    place("wooden_lantern_01", (3.75, -.55, .525), 20)
    light("PorchTable", "POINT", (3.72, -.62, .80), 34, (1, .60, .28), .05)
    place("vintage_suitcase", (-3.4, -.3, 0), 8, .75)
    place("fern_02", (-4.7, -.7, .0), 40, 1.0)
    place("wooden_barrels_01", (-4.9, -2.6, 0), 0, .8)
    # The porch lantern by the door, just lit
    tube("LanternArm", [(-1.02, -.02, 2.32), (-1.02, -.18, 2.44), (-1.02, -.34, 2.40), (-1.02, -.36, 2.28)], .012, black, 4)
    place("Lantern_01", (-1.02, -.36, 1.90), 0, .95)
    light("DoorLantern", "POINT", (-1.02, -.42, 2.08), 62, (1, .66, .36), .05)
    light("PorchFill", "AREA", (.6, -2.9, 2.6), 60, (1, .72, .48), 1.0, target=(0, -.6, 1.2))
    for x in (-3.6, 3.6):
        light("PorchEnd", "AREA", (x, -2.2, 2.75), 34, (1, .74, .50), .9, target=(x, -.9, .3))
    # The fort, close on the east side, with its tower and one lit slit
    fx = 7.2
    box("FortWall", (fx, -9, -3), (fx + 1.4, 12, 6.2), stone, 2.6, "z", .02)
    for i in range(11):
        box("Merlon", (fx - .02, -8.8 + i * 1.9, 6.2), (fx + 1.42, -7.7 + i * 1.9, 7.1), stone, 2.6, "z", .02)
    for i in range(4):
        box("Buttress", (fx - .7, -8 + i * 4.6, -3), (fx, -7 + i * 4.6, 4.4), slate, 2.2, "z", .03)
    lathe_wall = lathe("Tower", (fx + 1.4, -5.6), [(2.75, -9), (2.65, 9.5), (2.95, 9.8), (2.95, 11.0), (2.6, 11.0), (2.6, 10.2), (.0, 10.2)], stone, 72)
    wrap(lathe_wall, fx + 1.4, -5.6, 2.7, 2.6)
    a = math.radians(196)
    slit = box("TowerSlit", (-.02, -.22, -.75), (.04, .22, .75), plain("SlitGlow", (1, .70, .34), .4, emission=5 if not dawn else 2), 1, bevel=0)
    slit.location, slit.rotation_euler.z = (fx + 1.4 + 2.70 * math.cos(a), -5.6 + 2.70 * math.sin(a), 7.4), a
    tube("Beam", [(fx - .2, -2.0, 4.6), (fx - .2, -2.0, 4.6)], .01, black, 2)
    light("TowerSpill", "POINT", (fx + 1.4 + 3.4 * math.cos(a), -5.6 + 3.4 * math.sin(a), 7.4), 40, (1, .68, .36), .2)


def porch(dawn=False):
    grounds(dawn)
    inn_front(dawn)
    if dawn:
        kit.sky("lakeside_sunrise", .42, 100, (.86, .84, 1.0))
        light("Dawn", "SUN", (0, 0, 40), .9, (1, .70, .52), .03, target=(-9, 10, 34))
        light("DawnFill", "AREA", (-1, -6.5, 3.2), 120, (.80, .82, 1.0), 4, target=(1, 0, 1.2))
    else:
        kit.night(1.0)
        light("Moon", "SUN", (0, 0, 40), 1.3, (.60, .74, 1.0), .009, target=(12, 14, 14))


# ---------------------------------------------------------------------- THE LOBBY


def lobby():
    paper = kit.haven_material("floral_jacquard", (.62, .84, .66), 1.15)
    panel = kit.haven_material("dark_paneled_wood", (.95, .70, .50), 1.3)
    oak = kit.haven_material("wood_table_001", (.46, .26, .15), 1.0)
    boards, cream = kit.haven_material("old_wood_floor", (.90, .70, .52), 1.15), kit.haven_material("white_planks_clean", (.62, .57, .48), 1.0)
    stone = kit.haven_material("old_stone_wall", (.86, .80, .74), 1.0)
    brass, iron, void = plain("Brass", (.72, .48, .18), .28, 1), plain("OldIron", (.10, .085, .075), .5, .8), plain("Void", (.002, .002, .002), 1)
    W, D, H = 4.0, 7.0, 3.15
    box("LobbyFloor", (-W, 0, -.06), (W, D, 0), boards, 1.9, "y", 0)
    mesh_object("Rug", [(-1.9, 1.5, .012), (1.9, 1.5, .012), (1.9, 5.4, .012), (-1.9, 5.4, .012)], [(0, 1, 2, 3)], kit.haven_material("fabric_pattern_07", (.62, .28, .22), 1.0), False, [(0, 0), (2.2, 0), (2.2, 2.3), (0, 2.3)], .012)
    box("LobbyCeiling", (-W, 0, H), (W, D, H + .05), cream, 2, "x", 0)
    for y in (1.2, 3.0, 4.8, 6.6):
        box("CeilingBeam", (-W, y - .11, H - .24), (W, y + .11, H), oak, 1.6, "x", .01)
    door, bars = (-.62, .62, 0, 2.25), (-1.35, 1.35, .95, 2.35)
    kit.wall("LobbyS", "y", -.06, (-W, W), H, .12, paper, (door, (-3.1, -1.8, .95, 2.25), (1.8, 3.1, .95, 2.25)), 1.1)
    kit.wall("LobbyN", "y", D + .35, (-W, W), H, .7, stone, (bars,), 1.8, "z")
    kit.wall("LobbyW", "x", -W - .06, (0, D), H, .12, paper, (), 1.1)
    kit.wall("LobbyE", "x", W + .06, (0, D), H, .12, paper, (), 1.1)
    for x, side in ((-W, 1), (W, -1)):
        low, high = sorted((x, x + side * .035))
        gap = (2.85, 3.75) if side > 0 else (9, 9)
        for a, b in ((0, gap[0]), (gap[0], min(gap[1], D)), (min(gap[1], D), D)):
            if b - a > .05:
                box("Wainscot", (low, a + (.0016 if a == gap[0] else 0), 0), (high, b - (.0016 if b == gap[1] else 0), 1.02), panel, 1.3, "z", 0)
                box("DadoRail", (min(x, x + side * .06), a + (.0016 if a == gap[0] else 0), 1.02), (max(x, x + side * .06), b - (.0016 if b == gap[1] else 0), 1.09), oak, 1.4, "y", 0)
                box("Skirting", (min(x, x + side * .05), a, 0), (max(x, x + side * .05), b, .16), oak, 1.4, "y", 0)
    for a, b in ((-W, -.75), (.75, W)):
        box("WainscotS", (a, 0, 0), (b, .035, 1.0), panel, 1.3, "z", 0)
        box("DadoS", (a, 0, 1.0), (b, .06, 1.07), oak, 1.4, "x", 0)
    # The jib door: a hair of shadow through paper, rail and panel, and a scrape on the floor
    for y in (2.85, 3.75):
        box("JibLine", (-W - .002, y - .0016, .02), (-W + .0016, y + .0016, 2.12), void, 1, bevel=0)
        box("JibLine", (-W + .034, y - .0014, .02), (-W + .0365, y + .0014, 1.02), void, 1, bevel=0)
    box("JibLine", (-W - .002, 2.85, 2.118), (-W + .0016, 3.75, 2.121), void, 1, bevel=0)
    # The way in
    box("LobbyDoor", (-.56, -.10, .02), (.56, -.03, 2.2), oak, 1.2, "z")
    box("LobbyDoorBack", (-.64, -.17, 0), (.64, -.12, 2.28), oak, 1.2, "z", 0)
    for z0, z1 in ((.2, .95), (1.1, 1.98)):
        for x0, x1 in ((-.45, -.05), (.05, .45)):
            box("LobbyPanel", (x0, -.035, z0), (x1, -.005, z1), oak, 1, "z", .014)
    for a, b in (((-.75, -.04, 0), (-.6, .06, 2.36)), ((.6, -.04, 0), (.75, .06, 2.36)), ((-.8, -.04, 2.22), (.8, .07, 2.40))):
        box("LobbyTrim", a, b, oak, 1.2)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.032, location=(-.46, .02, 1.02))
    bpy.context.active_object.data.materials.append(brass)
    for wx in (-2.45, 2.45):
        kit.window(f"LobbyWindow{wx}", "y", -.06, wx - .65, wx + .65, .95, 2.25, oak, 3, 3)
        box("ShutterBack", (wx - .7, -.19, .9), (wx + .7, -.15, 2.3), kit.haven_material("wood_peeling_paint_weathered", (.12, .24, .20), 1.0), 1.3, "z")
        for side in (-1, 1):
            tent.drape("LobbyCurtain", (wx + side * .92 - .22, .10), (wx + side * .92 + .22, .10), 2.55, kit.haven_material("velour_velvet", (.17, .035, .04), 1.0), folds=5, depth=.045, bottom=.02)
        tube("CurtainPole", [(wx - 1.25, .11, 2.58), (wx + 1.25, .11, 2.58)], .018, brass, 4)
    # The barred window into the fort, and what the guests paid to see
    for i in range(9):
        cylinder("LobbyBar", (-1.2 + i * .3, D + .25, 1.65), .017, 1.5, iron, segments=14)
    for z in (1.25, 2.05):
        box("BarRail", (-1.35, D + .235, z), (1.35, D + .265, z + .045), iron, 1)
    box("BarSill", (-1.5, D - .10, .87), (1.5, D + .05, .96), oak, 1.4, "x", .01)
    for x0, x1, z0, z1 in ((-1.5, -1.35, .9, 2.5), (1.35, 1.5, .9, 2.5), (-1.5, 1.5, 2.35, 2.5)):
        box("BarFrame", (x0, D - .05, z0), (x1, D + .05, z1), oak, 1.2)
    plaster = kit.haven_material("white_planks_clean", (.90, .86, .76), 1.0)
    white = plain("Limewash", (.72, .68, .58), .9)
    del plaster
    box("CellWall", (-3.6, 9.9, -.5), (3.6, 10.0, 3.6), white, 2, bevel=0)
    for x in (-3.6, 3.6):
        box("CellSide", (x - .1, D + .7, -.5), (x + .1, 10, 3.6), stone, 1.8)
    box("CellTop", (-3.6, D + .7, 3.5), (3.6, 10, 3.6), stone, 1.8)
    box("CellFloor", (-3.6, D + .7, -.55), (3.6, 10, -.5), stone, 1.8)
    for name, x, tall in (("chains", -1.35, 2.7), ("lantern", .45, 2.5), ("tall_hat", 2.1, 2.8)):
        shadow = picture(f"Shadow{name}", f"figure_{name}_soft", (x, 9.885, .35 + tall / 2), tall * .58, tall)
        material = shadow.data.materials[0]
        nodes, links = material.node_tree.nodes, material.node_tree.links
        shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
        image = next(n for n in nodes if n.type == "TEX_IMAGE")
        fade = nodes.new("ShaderNodeMath")
        fade.operation, fade.inputs[1].default_value = "MULTIPLY", .86
        links.new(image.outputs["Alpha"], fade.inputs[0])
        links.new(fade.outputs[0], shader.inputs["Alpha"])
    light("CellLamp", "AREA", (0, 8.1, 1.2), 34, (1, .72, .40), .5, target=(0, 9.9, 1.5))
    # Clock on the west wall, moose over the fireplace
    place("vintage_grandfather_clock_01", (-W + .30, 4.35, 0), 90, 1.0)
    box("ChimneyBreast", (-W, 5.15, 0), (-W + .42, 6.75, H), stone, 1.8, "z", .01)
    box("Hearth", (-W, 5.0, 0), (-W + .95, 6.9, .08), stone, 1.4, "y", .01)
    box("FireHole", (-W + .30, 5.52, .08), (-W + .428, 6.38, .95), void, 1, bevel=0)
    box("Mantel", (-W, 5.02, 1.28), (-W + .62, 6.88, 1.38), oak, 1.4, "y", .012)
    place("brass_candleholders", (-W + .50, 5.35, 1.38), 80, 1.0)
    place("mantel_clock_01", (-W + .50, 5.95, 1.38), 90, .01)
    moose(-W + .42, 5.95, 2.15)
    bark, ember = kit.haven_material("wood_table_001", (.16, .10, .07), 1.0), plain("Ash", (.10, .095, .09), .95)
    for i, (y, z) in enumerate(((5.75, .14), (5.95, .14), (6.15, .14), (5.85, .25), (6.05, .25))):
        cylinder("Log", (-W + .48, y, z + .02), .05, .42, bark, "x", 12)
    box("Ashes", (-W + .31, 5.6, .08), (-W + .7, 6.3, .10), ember, 1)
    # Under the sheets, a hotel holding its breath
    sheeted(2.75, 6.1, 1.9, .85, .46, 180, .42)
    sheeted(-2.9, 1.0, .95, .85, .52, 200, .42)
    sheeted(2.6, .85, 1.1, 1.1, .74)
    sheeted(-1.95, 6.35, .62, .62, 1.05)
    # One armchair has been used, and one table laid for two
    place("ArmChair_01", (1.75, 5.55, .012), -35, 1.0)
    place("ArmChair_01", (.05, 5.85, .012), 25, 1.0)
    table = lathe("TeaTable", (.98, 5.35), [(.0, .66), (.40, .66), (.405, .675), (.40, .69), (.0, .69)], oak, 64)
    lathe("TeaStem", (.98, 5.35), [(.20, .012), (.19, .03), (.05, .06), (.035, .30), (.05, .55), (.09, .66)], oak, 36)
    del table
    china, tea = plain("China", (.80, .78, .72), .18), plain("Tea", (.10, .035, .012), .08)
    silver = plain("Silver", (.80, .78, .74), .18, 1)
    top = .69
    lathe("Tray", (.98, 5.35), [(.0, top), (.31, top), (.33, top + .02), (.34, top + .022), (.32, top + .006), (.0, top + .006)], silver, 64)
    lathe("Teapot", (.98, 5.50), [(.0, top + .008), (.05, top + .008), (.078, top + .045), (.080, top + .075), (.055, top + .115), (.030, top + .122), (.0, top + .130)], china, 40)
    lathe("TeaKnob", (.98, 5.50), [(.0, top + .150), (.010, top + .145), (.008, top + .128), (.0, top + .128)], china, 20)
    tube("Spout", [(1.05, 5.50, top + .045), (1.09, 5.50, top + .065), (1.115, 5.50, top + .115)], .010, china, 5)
    tube("Handle", [(.905, 5.50, top + .10), (.865, 5.50, top + .11), (.858, 5.50, top + .06), (.90, 5.50, top + .045)], .006, china, 5)
    for x, y, used in ((.80, 5.24, True), (1.16, 5.24, False)):
        lathe("Saucer", (x, y), [(.0, top + .008), (.03, top + .008), (.068, top + .020), (.070, top + .022), (.03, top + .013), (.0, top + .013)], china, 40)
        lathe("Cup", (x, y), [(.0, top + .015), (.020, top + .015), (.036, top + .045), (.042, top + .072), (.040, top + .072), (.033, top + .045), (.0, top + .020)], china, 40)
        tube("CupHandle", [(x + .040, y, top + .062), (x + .062, y, top + .060), (x + .056, y, top + .036), (x + .034, y, top + .036)], .0035, china, 4)
        if used:
            cylinder("Dregs", (x, y, top + .034), .028, .001, tea, segments=30)
        spoon = [(x + .005, y - .092, top + .015), (x - .02, y - .090, top + .016), (x - .065, y - .086, top + .013)] if not used else [(x + .045, y - .035, top + .027), (x + .02, y - .055, top + .026), (x - .035, y - .06, top + .024)]
        tube("Spoon", spoon, .0028, silver, 4)
        bowl = lathe("SpoonBowl", (0, 0), [(.0, .0), (.010, .001), (.013, .004)], silver, 20, .7)
        bowl.location = spoon[0]
    # The desk on the east wall: telephone, register, radio, bell and keys
    cx = W - .95
    box("DeskFront", (cx - .30, 2.05, 0), (cx - .24, 4.55, 1.02), panel, 1.2, "z")
    for y in (2.05, 4.49):
        box("DeskEnd", (cx - .30, y, 0), (cx + .35, y + .06, 1.02), panel, 1.2, "z")
    box("DeskTop", (cx - .38, 1.98, 1.02), (cx + .42, 4.62, 1.075), oak, 1.4, "y", .010)
    box("DeskShelf", (cx - .25, 2.1, .0), (cx + .30, 4.5, .06), oak, 1.4, "y")
    t = 1.075
    leather = plain("BookLeather", (.10, .035, .025), .5)
    for w, d, z0, z1, m in ((.33, .235, 0, .018, leather), (.31, .215, .016, .038, plain("PageEdge", (.72, .64, .48), .8))):
        part = box("RegisterBook", (-w, -d, z0), (w, d, z1), m, 1)
        part.location, part.rotation_euler.z = (cx - .06, 3.22, t), math.radians(-90)
    picture("Tunes", "tunes", (cx - .06, 3.22, t + .0395), .62, .42, -90, True)
    phones.desk_phone((cx + .02, 2.42, t), -112)
    walkie(cx - .14, 3.95, t, -98)
    lathe("Bell", (cx - .20, 3.68), [(.045, t), (.045, t + .008), (.040, t + .012), (.036, t + .030), (.020, t + .042), (.0, t + .045)], brass, 36)
    lathe("BellKnob", (cx - .20, 3.68), [(.0, t + .058), (.006, t + .056), (.006, t + .044), (.0, t + .044)], brass, 16)
    place("vintage_oil_lamp", (cx + .16, 4.25, t), 0, .62)
    light("DeskLamp", "POINT", (cx + .10, 4.22, t + .42), 40, (1, .70, .40), .05)
    box("KeyBoard", (W - .05, 2.55, 1.45), (W - .02, 4.05, 2.35), oak, 1.2, "y")
    for r in range(3):
        for i in range(8):
            y, z = 2.68 + i * .175, 2.24 - r * .28
            cylinder("KeyHook", (W - .065, y, z), .004, .03, brass, "x", 10)
            if pick.random() < .82:
                tube("Key", [(W - .070, y, z - .005), (W - .068, y, z - .05), (W - .068, y, z - .085)], .0035, brass, 3)
                cylinder("KeyTag", (W - .068, y, z - .105), .020, .004, plain("KeyTag", (.42, .06, .04), .5), "x", 20)
    for x, y, turn, page, w, h in ((-W + .03, 1.75, 90, "art_lodge", .66, .50), (W - .03, 1.15, -90, "art_canoe", .60, .46), (W - .03, 5.35, -90, "art_lake", .66, .50)):
        s = 1 if x < 0 else -1
        box("Frame", (min(x - s * .03, x + s * .012), y - w / 2 - .05, 1.75 - h / 2 - .05), (max(x - s * .03, x + s * .012), y + w / 2 + .05, 1.75 + h / 2 + .05), oak, 1, "y", .008)
        picture("Framed", page, (x + s * .014, y, 1.75), w, h, turn, rough=.3)
    place("lantern_chandelier_01", (0, 3.9, H - .22), 0, 1.0)
    light("Chandelier", "POINT", (0, 3.9, 2.35), 175, (1, .70, .42), .10)
    light("LobbyFill", "AREA", (0, 2.4, 2.8), 120, (1, .76, .52), 2.0, target=(0, 4.0, 0))
    light("TeaGlow", "SPOT", (.9, 4.3, 2.7), 46, (1, .78, .52), .06, target=(.98, 5.35, .7)).data.spot_size = math.radians(42)
    light("ClockGlow", "AREA", (-2.2, 3.8, 2.7), 60, (1, .74, .48), .5, target=(-4, 3.9, 1.2))
    light("MooseGlow", "AREA", (-1.6, 5.2, 2.75), 140, (1, .74, .48), .4, target=(-3.5, 5.95, 2.2))
    light("SheetBlue", "AREA", (2.6, 1.6, 2.7), 14, (.55, .68, 1.0), 1.0, target=(2.6, .8, .4))
    light("LobbyDoorGlow", "AREA", (0, 2.4, 2.8), 60, (1, .76, .52), .9, target=(0, 0, 1.2))
    kit.sky("rogland_moonlit_night", .02)


# ---------------------------------------------------------------------- THE TOWER


def tower():
    stone = kit.haven_material("stone_wall_04", (.84, .78, .72), 1.0)
    boards, oak = kit.haven_material("wood_planks_dirt", (.74, .54, .38), 1.0), kit.haven_material("wood_table_001", (.50, .29, .17), 1.0)
    iron, brass, void = plain("OldIron", (.10, .085, .075), .5, .8), plain("Brass", (.72, .48, .18), .26, 1), plain("Void", (.002, .002, .002), 1)
    R, H, sides = 2.6, 3.0, 8
    cylinder("TowerFloor", (0, 0, -.05), R + .4, .1, boards, segments=64)
    floor = [o for o in bpy.data.objects if o.name.startswith("TowerFloor")][0]
    layer = floor.data.uv_layers.active
    for loop in floor.data.loops:
        co = floor.data.vertices[loop.vertex_index].co
        layer.data[loop.index].uv = (co.x / 1.9, co.y / 1.9)
    # Eight walls. North has the great window; the flanking pair have slits.
    width = 2 * R * math.tan(math.pi / sides)
    for i in range(sides):
        a = math.pi / 2 - i * math.tau / sides
        spans = {0: [(-.80, .80, .72, 2.45)], 1: [(-.16, .16, .9, 2.2)], 7: [(-.16, .16, .9, 2.2)]}.get(i, [])
        before = set(bpy.data.objects)
        kit.wall(f"Tower{i}", "y", .25, (-width / 2 - .11, width / 2 + .11), H, .5, stone, spans, 1.9, "z")
        turn = Matrix.Rotation(a - math.pi / 2, 4, "Z") @ Matrix.Translation((0, R, 0))
        bpy.context.view_layer.update()
        for obj in set(bpy.data.objects) - before:
            obj.matrix_world = turn @ obj.matrix_world
    for i in range(16):
        a = math.tau * i / 16
        tube("RoofRib", [(2.7 * math.cos(a), 2.7 * math.sin(a), H - .05), (0, 0, H + 1.5)], .05, oak, 3)
    cone = [(3.1 * math.cos(math.tau * i / 48), 3.1 * math.sin(math.tau * i / 48), H - .12) for i in range(48)] + [(0, 0, H + 1.62)]
    mesh_object("TowerRoof", cone, [(i, (i + 1) % 48, 48) for i in range(48)], kit.haven_material("weathered_planks", (.56, .42, .30), 1.0), False, [(i / 4, 0) for i in range(48)] + [(6, 2)])
    box("WindowSill", (-.95, R - .08, .66), (.95, R + .5, .73), oak, 1.2, "x", .01)
    # The signal lamp, aimed down the valley, with a shutter handle worn bright
    lx, ly, lz = 0, 1.72, 1.42
    fresnel(lx, ly + .30, lz, .40, 180)
    drum = lathe("LampDrum", (0, 0), [(.0, -.30), (.24, -.30), (.34, -.16), (.40, .22), (.40, .27), (.38, .27)], plain("LampJapan", (.02, .045, .038), .35, .3), 56)
    drum.location, drum.rotation_euler = (lx, ly, lz), (math.radians(-90), 0, 0)
    for z in (-.24, .20):
        band = lathe("LampBand", (0, 0), [(.405, z), (.412, z), (.412, z + .03), (.405, z + .03)], brass, 56)
        band.location, band.rotation_euler = (lx, ly, lz), (math.radians(-90), 0, 0)
        if z < 0:
            band.scale = (.72, .72, 1)
    lathe("LampStand", (lx, ly), [(.30, .0), (.28, .04), (.08, .10), (.055, .5), (.075, .95), (.05, 1.0)], iron, 40)
    tube("Yoke", [(lx - .46, ly, lz), (lx - .44, ly, lz - .30), (lx, ly, lz - .47), (lx + .44, ly, lz - .30), (lx + .46, ly, lz)], .022, brass, 5)
    tube("ShutterArm", [(lx + .40, ly - .10, lz + .05), (lx + .56, ly - .22, lz + .02), (lx + .60, ly - .42, lz - .04)], .011, brass, 4)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.032, location=(lx + .60, ly - .43, lz - .045))
    bpy.context.active_object.data.materials.append(oak)
    lathe("LampVent", (lx, ly), [(.09, lz + .36), (.09, lz + .47), (.13, lz + .48), (.10, lz + .53), (.0, lz + .54)], plain("LampJapan", (.02, .045, .038), .35, .3), 32)
    cylinder("PeepGlow", (lx, ly - .302, lz), .05, .004, plain("PeepGlow", (1, .62, .26), .3, emission=5), "y", 32)
    light("LampLeak", "POINT", (lx, ly - .45, lz + .35), 18, (1, .64, .32), .05)
    # The desk where he keeps his log, on the east side
    dx, dy = 1.86, .10
    box("LogTop", (dx - .36, dy - .72, .735), (dx + .42, dy + .72, .775), oak, 1.2, "y", .008)
    for x in (-.30, .36):
        for y in (-.66, .66):
            box("LogLeg", (dx + x - .03, dy + y - .03, 0), (dx + x + .03, dy + y + .03, .735), oak, 1)
    box("LogApron", (dx - .33, dy - .69, .64), (dx + .38, dy + .69, .735), oak, 1.2, "y")
    t = .776
    leather = plain("BookLeather", (.05, .06, .09), .5)
    for w, d, z0, z1, m in ((.235, .18, 0, .014, leather), (.225, .172, .012, .026, plain("PageEdge", (.72, .64, .48), .8))):
        part = box("LogBook", (-w, -d, z0), (w, d, z1), m, 1)
        part.location, part.rotation_euler.z = (dx - .10, dy + .10, t), math.radians(-88)
    picture("Signals", "signals", (dx - .10, dy + .10, t + .0275), .44, .337, -88, True)
    cylinder("Pencil", (dx - .15, dy - .20, t + .005), .004, .17, plain("Pencil", (.62, .38, .05), .4), "y", 8)
    mint = plain("Peppermint", (.86, .80, .76), .25)
    lathe("MintTin", (dx + .06, dy - .42), [(.0, t), (.062, t), (.062, t + .032), (.058, t + .032), (.058, t + .006), (.0, t + .006)], plain("TinRed", (.36, .03, .03), .3, .5), 40)
    lid = lathe("MintLid", (0, 0), [(.0, .0), (.064, .0), (.064, .012), (.060, .012), (.060, .003), (.0, .003)], plain("TinRed", (.36, .03, .03), .3, .5), 40)
    lid.location, lid.rotation_euler = (dx + .15, dy - .52, t + .055), (math.radians(20), math.radians(66), 0)
    for i in range(9):
        a, r = i * 2.4, .012 + .004 * i
        cylinder("Mint", (dx + .06 + r * math.cos(a), dy - .42 + r * math.sin(a), t + .012 + .003 * (i % 3)), .011, .007, mint, segments=18)
    place("vintage_oil_lamp", (dx + .20, dy + .52, t), 0, .56)
    light("LogLamp", "POINT", (dx + .14, dy + .48, t + .40), 24, (1, .68, .38), .05)
    chair = place("dining_chair_02", (dx - .82, dy + .04, 0), 100, 1.0)
    del chair
    velvet = kit.haven_material("quatrefoil_jacquard_fabric", (.10, .22, .34), 1.0)
    phones.loft("Cushion", [(.0, .16, .16, 0), (.012, .195, .19, 0), (.035, .205, .20, 0), (.058, .19, .185, 0), (.066, .14, .14, 0)], velvet, 48, 4.5)
    cushion = bpy.data.objects["Cushion"]
    cushion.location, cushion.rotation_euler.z = (dx - .80, dy + .04, .475), math.radians(100)
    layer = cushion.data.uv_layers.new(name="UVMap")
    for loop in cushion.data.loops:
        co = cushion.data.vertices[loop.vertex_index].co
        layer.data[loop.index].uv = (co.x * 2.2, co.y * 2.2)
    for s in (-1, 1):
        bx, by = dx - 1.0, dy + .04 + s * .16
        tube("Bow", [(bx, by, .50), (bx - .03, by + .05, .52), (bx - .01, by + .09, .49), (bx, by, .50), (bx - .03, by - .05, .52), (bx - .01, by - .09, .49), (bx, by, .50)], .006, plain("Ribbon", (.08, .18, .30), .5), 3)
    # The map, west; the stairs down, south
    board = box("MapBoard", (-R + .02, -.72, 1.05), (-R + .05, .72, 2.10), oak, 1.2, "y", .006)
    del board
    picture("Ways", "ways", (-R + .056, 0, 1.575), 1.36, .978, 90)
    light("MapLamp", "SPOT", (-1.0, .1, 2.75), 40, (1, .76, .50), .05, target=(-R, 0, 1.55)).data.spot_size = math.radians(62)
    box("StairWell", (-.75, -2.35, .001), (.75, -1.55, .004), void, 1, bevel=0)
    for i in range(3):
        box("StairTread", (-.72, -1.80 - i * .26, -.20 - i * .2), (.72, -1.56 - i * .26, -.16 - i * .2), boards, 1.4, "x")
    for x in (-.80, .80):
        box("Newel", (x - .04, -1.58, 0), (x + .04, -1.50, 1.05), oak, 1)
        tube("StairRail", [(x, -1.54, .98), (x, -2.55, .98)], .026, oak, 4)
        for i in range(5):
            cylinder("StairBaluster", (x, -1.72 - i * .18, .49), .012, .98, iron, segments=10)
    place("wooden_crate_01", (-1.55, 1.45, 0), 40)
    place("vintage_binocular", (-1.52, 1.43, .37), 70, 1.1)
    place("binder_notebook", (-1.75, 1.60, .345), 30, .8)
    light("TowerFill", "AREA", (.3, -.9, 2.75), 62, (1, .76, .54), 1.2, target=(.2, .9, .6))
    light("TowerMoon", "AREA", (0, R + 1.2, 2.2), 34, (.56, .70, 1.0), 1.2, target=(0, 0, .6))
    # The night outside
    trees = [conifer(f"TowerTree{i}", h, i + 60) for i, h in enumerate((10, 14))]
    for i in range(130):
        a, r = pick.uniform(.12, math.pi - .12), pick.uniform(24, 90)
        clone = bpy.data.objects.new("Fir", pick.choice(trees).data)
        clone.location, clone.scale = (r * math.cos(a), r * math.sin(a), -19 - r * .12), [pick.uniform(.7, 1.2)] * 3
        bpy.context.collection.objects.link(clone)
    for tree in trees:
        tree.location.z = -90
    kit.night(.9)


# ---------------------------------------------------------------------- THE FORT


def court():
    stone, slate = kit.haven_material("stone_wall_04", (.82, .78, .74), 1.0), kit.haven_material("old_stone_wall", (.66, .60, .54), 1.0)
    flags = kit.haven_material("stone_floor", (.62, .58, .54), 1.0)
    oak, timber = kit.haven_material("wood_table_001", (.46, .27, .16), 1.0), kit.haven_material("weathered_planks", (.64, .50, .38), 1.0)
    iron, copper, void, rope = plain("OldIron", (.10, .085, .075), .5, .8), plain("PipeLead", (.34, .33, .31), .38, .85), plain("Void", (.002, .002, .002), 1), plain("Rope", (.40, .29, .16), .9)
    brass = plain("Brass", (.72, .48, .18), .28, 1)
    box("Flags", (-6, -6, -.08), (6, 6, 0), flags, 2.2, "x", 0)
    kit.wall("CourtN", "y", 5.4, (-6, 6), 5.4, .8, stone, ((-1.02, 1.02, 0, 2.85),), 2.4, "z")
    kit.wall("CourtS", "y", -5.4, (-6, 6), 5.4, .8, stone, (), 2.4, "z")
    kit.wall("CourtW", "x", -5.4, (-5, 5), 5.4, .8, stone, ((-1.35, 1.75, 1.05, 3.05),), 2.4, "z")
    kit.wall("CourtE", "x", 5.4, (-5, 5), 5.4, .8, stone, ((1.0, 1.95, 0, 2.05),), 2.4, "z")
    for i in range(7):
        for x, y in ((-5.4 + i * 1.8, 5.4), (-5.4 + i * 1.8, -5.4), (-5.4, -5.0 + i * 1.8), (5.4, -5.0 + i * 1.8)):
            box("CourtMerlon", (x - .45, y - .42, 5.4), (x + .45, y + .42, 6.2), stone, 2.4, "z", .02)
    # The keep's tower over the north-east corner
    keep = lathe("Keep", (5.6, 5.6), [(2.6, -1), (2.5, 10.5), (2.8, 10.8), (2.8, 12), (.0, 12)], kit.haven_material("old_stone_wall", (.50, .47, .44), 1.0), 60)
    wrap(keep, 5.6, 5.6, 2.5, 2.4)
    slit = box("KeepSlit", (-.2, -.03, -.6), (.2, .03, .6), plain("SlitGlow", (1, .70, .34), .4, emission=5), 1, bevel=0)
    slit.location, slit.rotation_euler.z = (5.6 - 2.54 * math.sin(.72), 5.6 - 2.54 * math.cos(.72), 8.4), -.72
    # The gate to the cells, with a note in chalk
    place("large_castle_door", (.05, 5.16, 0), 0, 1.0)
    box("GateBack", (-1.06, 5.36, 0), (1.06, 5.42, 2.9), void, 1, bevel=0)
    chalk = plain("Chalk", (.78, .76, .70), .9)
    text("EVENING PERFORMANCE", (-.52, 4.905, 2.34), .052, chalk)
    text("NINE O'CLOCK", (-.52, 4.905, 2.26), .060, chalk)
    # The pipes: five slots in the west wall where the wind comes through
    box("PipeBack", (-5.82, -1.35, 1.05), (-5.74, 1.75, 3.05), void, 1, bevel=0)
    for z in (1.02, 3.02):
        box("PipeRail", (-5.12, -1.45, z), (-4.92, 1.85, z + .09), oak, 1.4, "y", .008)
    for i in range(6):
        y = -1.35 + i * .62
        box("PipePost", (-5.06, y - .03, 1.05), (-4.98, y + .03, 3.05), oak, 1.4)
    for i in range(5):
        y = -1.04 + i * .62
        lathe("PipeSocket", (-5.02, y), [(.075, 1.11), (.10, 1.11), (.10, 1.17), (.075, 1.17), (.075, 1.11)], brass, 30)
    # ...and the five pipes, in a heap below them
    for i, (length, y, z, turn) in enumerate(((1.22, .2, .06, 84), (.98, -.28, .06, 97), (.81, .72, .06, 71), (.61, -.02, .17, 88), (.61, .52, .17, 101))):
        pipe = lathe("Pipe", (0, 0), [(.046, 0), (.054, 0), (.054, length), (.046, length), (.046, 0)], copper, 36)
        a = math.radians(turn)
        pipe.rotation_euler = (math.pi / 2, 0, a)
        pipe.location = (-4.35 - length / 2 * math.sin(a), y + length / 2 * math.cos(a), z)
        pipe.location = (-4.35, y, z)
        pipe.matrix_world = Matrix.Translation((-4.35, y, z)) @ Matrix.Rotation(a - math.pi / 2, 4, "Z") @ Matrix.Rotation(math.pi / 2, 4, "X") @ Matrix.Translation((0, 0, -length / 2))
        if i == 4:
            rag = lathe("Rag", (0, 0), [(.0, length + .03), (.03, length + .025), (.045, length), (.045, length - .05), (.0, length - .05)], plain("Rag", (.42, .10, .08), .9), 20)
            rag.matrix_world = pipe.matrix_world
    # The hidden door in the east wall, and a crate standing against it under a tripod hoist
    box("HiddenDoor", (5.06, 1.02, .02), (5.12, 1.93, 2.03), timber, 1.4, "z")
    for z in (.35, 1.65):
        box("HiddenStrap", (5.03, 1.05, z), (5.07, 1.90, z + .07), iron, 1)
    cx, cy = 4.42, 1.48
    for i in range(6):
        box("CrateBoard", (cx - .50, cy - .52 + i * .175, .03), (cx + .50, cy - .355 + i * .175, .95), timber, 1.2, "z", .006)
    box("CrateLid", (cx - .53, cy - .55, .95), (cx + .53, cy + .55, 1.0), timber, 1.2, "y", .006)
    for z in (.10, .78):
        box("CrateBatten", (cx - .53, cy - .55, z), (cx - .49, cy + .55, z + .10), oak, 1.2, "y")
    ink = plain("StencilInk", (.012, .010, .009), .8)
    text("THEATRICAL", (cx - .535, cy, .56), .115, ink, "west")
    text("EQUIPMENT", (cx - .535, cy, .43), .115, ink, "west")
    text("200 LBS.", (cx - .535, cy, .30), .085, ink, "west")
    peak = Vector((cx, cy, 3.55))
    for fx, fy in ((cx - .95, cy - 1.05), (cx - .95, cy + 1.05), (cx + .55, cy)):
        tube("HoistLeg", [(fx, fy, 0), tuple(peak)], .052, oak, 5)
    tube("HoistLash", [(cx - .08, cy, 3.44), (cx + .08, cy - .05, 3.47), (cx + .03, cy + .08, 3.40), (cx - .08, cy, 3.42)], .03, rope, 4)
    for z, wheels in ((3.12, 2), (1.62, 2)):
        box("BlockCheek", (cx - .075, cy - .075, z - .12), (cx - .05, cy + .075, z + .12), oak, 1, bevel=.01)
        box("BlockCheek", (cx + .05, cy - .075, z - .12), (cx + .075, cy + .075, z + .12), oak, 1, bevel=.01)
        for w in range(wheels):
            sheave = lathe("Sheave", (0, 0), [(.012, -.018), (.075, -.018), (.062, 0), (.075, .018), (.012, .018)], brass, 36)
            sheave.location, sheave.rotation_euler = (cx - .022 + w * .044, cy, z), (0, math.pi / 2, 0)
    tube("BlockTop", [(cx, cy, 3.24), (cx, cy, 3.40)], .014, iron, 4)
    tube("CrateSling", [(cx - .45, cy - .5, 1.0), (cx, cy, 1.48), (cx + .45, cy + .5, 1.0)], .014, rope, 4)
    tube("CrateSling", [(cx - .45, cy + .5, 1.0), (cx, cy, 1.48), (cx + .45, cy - .5, 1.0)], .014, rope, 4)
    for k in range(9):
        a = k * .7
        tube("RopeCoil", [(3.05 + .20 * math.cos(a + i * .7) + .01 * k, .45 + .20 * math.sin(a + i * .7), .02 + k * .012) for i in range(10)], .013, rope, 4)
    # More of the same, stacked and stencilled
    for x, y, z, turn, name in ((-3.9, 3.9, 0, 8, "wooden_crate_02"), (-3.9, 3.95, .45, -4, "wooden_crate_02"), (-2.7, 4.35, 0, 90, "wooden_crate_01"), (3.4, 4.3, 0, 0, "old_military_crate"), (3.3, 4.35, .3, 6, "wooden_crate_01")):
        place(name, (x, y, z), turn, 1.0)
    gauze = kit.haven_material("rough_linen", (.90, .92, .96), 1.0)
    tent.drape("Chiffon", (-4.5, 3.62), (-3.3, 3.70), .92, gauze, folds=7, depth=.05, bottom=.05)
    place("cannon_01", (1.9, -3.7, 0), 0, 1.0)
    place("wine_barrel_01", (.72, .70, 0), 0, 1.0)
    bpy.context.view_layer.update()
    top = max((o.matrix_world @ Vector(c)).z for o in bpy.data.objects if "wine_barrel" in o.name and o.type == "MESH" and not o.hide_render for c in o.bound_box)
    print("BARREL", round(top, 3))
    walkie(.69, .66, top, -16)
    place("kite_shield", (-2.6, -4.93, 1.9), 180, 1.0)
    place("kite_shield", (-.6, -4.93, 1.9), 180, 1.0)
    # Burt's lantern, a torch bracket, and a little weather
    place("Lantern_01", (-2.6, 1.6, 0), 30, 1.15)
    light("CourtLantern", "POINT", (-2.5, 1.5, .55), 62, (1, .60, .28), .06)
    for x in (-1.6, 1.6):
        tube("GateBracket", [(x, 5.0, 2.35), (x, 4.75, 2.45), (x, 4.62, 2.38)], .016, iron, 4)
        place("wooden_lantern_01", (x, 4.62, 1.82), 0, .95)
        light("GateLamp", "POINT", (x, 4.52, 2.10), 44, (1, .64, .32), .05)
    light("HoistLamp", "AREA", (2.2, .4, 3.9), 92, (1, .74, .48), .7, target=(4.6, 1.5, .9))
    light("PipeLamp", "AREA", (-2.6, .2, 3.9), 74, (1, .76, .52), .7, target=(-5.0, .2, 1.4))
    light("CannonLamp", "AREA", (.6, -1.6, 4.2), 80, (1, .76, .52), .7, target=(1.2, -4.8, .8))
    light("CourtFill", "AREA", (0, -2.8, 4.6), 95, (.62, .74, 1.0), 3.0, target=(0, 1, 0))
    kit.night(1.0)
    light("Moon", "SUN", (0, 0, 40), 1.2, (.60, .74, 1.0), .009, target=(12, 14, 14))


def cells():
    stone, slate = kit.haven_material("stone_wall_04", (.80, .74, .68), 1.0), kit.haven_material("old_stone_wall", (.62, .56, .50), 1.0)
    flags, oak = kit.haven_material("stone_floor", (.56, .52, .48), 1.0), kit.haven_material("wood_table_001", (.46, .27, .16), 1.0)
    iron, brass, void = plain("OldIron", (.10, .085, .075), .5, .8), plain("Brass", (.72, .48, .18), .28, 1), plain("Void", (.002, .002, .002), 1)
    white, black = plain("Limewash", (.76, .72, .63), .92), plain("Japan", (.018, .018, .020), .32, .5)
    W, D, H = 1.9, 9.6, 3.1
    box("CellsFloor", (-4.4, -1.2, -.08), (4.4, D + .4, 0), flags, 2.2, "y", 0)
    kit.wall("CellsS", "y", -.7, (-4.4, 4.4), H, .4, stone, ((-.75, .75, 0, 2.3),), 2.2, "z")
    place("large_castle_door", (.0, -.62, 0), 180, .78)
    box("CellsDoorBack", (-.8, -.92, 0), (.8, -.88, 2.35), void, 1, bevel=0)
    box("CellsVault", (-4.4, -1, H), (4.4, D + .4, H + .1), slate, 2.2, "y", 0)
    for y in (.2, 2.9, 5.6):
        for i in range(12):
            a0, a1 = math.pi * i / 12, math.pi * (i + 1) / 12
            r0, r1 = 1.72, 2.05
            block = mesh_object("Arch", [(r * math.cos(a), y + dy, 1.55 + r * math.sin(a) * .74) for dy in (-.16, .16) for a in (a0, a1) for r in (r0, r1)], [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], slate, False, [(i * .37 + u + s, v) for s in (0, .2) for u, v in ((0, 0), (.2, 0), (0, .25), (.2, .25))])
            block.modifiers.new("Bevel", "BEVEL").width = .008
        for x in (-W, W):
            box("Pier", (x - .18, y - .2, 0), (x + .18, y + .2, 1.6), slate, 1.6, "z", .012)
    # Cells either side, behind bars, with nobody in them
    for side in (-1, 1):
        x = side * W
        kit.wall(f"CellBack{side}", "x", side * 4.0, (-.7, 7.2), H, .3, stone, (), 2.2, "z")
        for y in (2.9, 5.6, 7.2):
            box("CellDivide", (min(x, side * 4), y - .12, 0), (max(x, side * 4), y + .12, H), stone, 2.2, "z", 0)
        for y0, y1 in ((.45, 2.7), (3.15, 5.4), (5.85, 7.0)):
            for i in range(int((y1 - y0) / .15) + 1):
                cylinder("CellBar", (x, y0 + i * .15, 1.35), .013, 2.7, iron, segments=12)
            for z in (.35, 1.35, 2.45):
                box("CellRail", (x - .014, y0 - .1, z), (x + .014, y1 + .1, z + .05), iron, 1)
    place("old_bed_frame", (3.1, 1.6, 0), 0, 1.0)
    place("old_bed_frame", (-3.1, 4.3, 0), 0, 1.0)
    # Beyond the cells the passage opens to a white wall. The barred window on the left belongs to the lobby.
    kit.wall("EndW", "x", -4.0, (7.2, D), H, .3, stone, ((7.75, 9.0, .95, 2.35),), 2.2, "z")
    kit.wall("EndE", "x", 4.0, (7.2, D), H, .3, stone, (), 2.2, "z")
    for i in range(8):
        cylinder("WindowBar", (-4.0, 7.83 + i * .156, 1.65), .014, 1.42, iron, segments=12)
    box("LobbyGlow", (-4.9, 7.3, .5), (-4.85, 9.4, 2.8), plain("LobbyGlow", (1, .66, .36), .5, emission=.8), 1, bevel=0)
    box("WhiteEnd", (-3.85, D, 0), (3.85, D + .1, H), white, 2, bevel=0)
    # A workbench made of crates: lamp, turntable, and a row of paper men
    bx, by, t = .0, 3.55, .82
    for x in (-.55, .55):
        box("BenchCrate", (bx + x - .28, by - .30, 0), (bx + x + .28, by + .30, t - .05), kit.haven_material("weathered_planks", (.64, .50, .38), 1.0), 1.1, "x", .01)
    box("BenchTop", (bx - 1.0, by - .38, t - .05), (bx + 1.0, by + .38, t), oak, 1.4, "x", .008)
    lathe("LampBase", (bx, by), [(.0, t), (.085, t), (.08, t + .02), (.03, t + .04), (.03, t + .10), (.055, t + .12), (.055, t + .15), (.0, t + .15)], brass, 36)
    bulb(bx, by, t + .20, .020, (1, .76, .42), 14)
    box("LampShade", (bx - .14, by - .15, t + .02), (bx + .14, by - .13, t + .42), black, 1, bevel=.002)
    for s in (-1, 1):
        wing = box("LampWing", (0, -.007, .02), (.20, .007, .42), black, 1, bevel=.002)
        wing.location, wing.rotation_euler.z = (bx + s * .14, by - .14, t), math.radians(90 - s * 34)
    # The ring turns around the lamp, so every shadow walks the same way
    box("Phonograph", (bx - .30, by - .30, t), (bx + .30, by + .30, t + .012), oak, 1, bevel=.004)
    lathe("Platter", (bx, by), [(.10, t + .014), (.27, t + .014), (.275, t + .022), (.27, t + .030), (.10, t + .030)], plain("Platter", (.05, .05, .055), .5), 72)
    paper = plain("BlackCard", (.012, .011, .012), .85)
    for i, name in enumerate(("chains", "lantern", "tall_hat")):
        a = math.radians((73, 92, 109)[i])
        figure = picture(f"Paper{name}", f"figure_{name}_soft", (bx + .245 * math.cos(a), by + .245 * math.sin(a), t + .165), .105, .18, math.degrees(a) - 90)
        shader = next(n for n in figure.data.materials[0].node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        image = next(n for n in figure.data.materials[0].node_tree.nodes if n.type == "TEX_IMAGE")
        figure.data.materials[0].node_tree.links.new(image.outputs["Alpha"], shader.inputs["Alpha"])
    del paper
    light("ShadowLamp", "POINT", (bx, by, t + .20), 210, (1, .76, .44), .006)
    # Spare figures, scissors, a chain on a nail, and the radio
    for i, name in enumerate(("tall_hat", "chains")):
        picture(f"Spare{name}", f"figure_{name}_soft", (bx - .62 + i * .16, by + .02 * i, t + .004 + .001 * i), .15, .26, 24 - i * 40, True)
    walkie(.72, by - .10, t, 14)
    for k in range(22):
        z = 1.72 - k * .032
        for y in (3.44, 3.56):
            link = lathe("ChainLink", (0, 0), [(.010, -.003), (.017, -.003), (.017, .003), (.010, .003), (.010, -.003)], iron, 16, 1.7)
            link.location, link.rotation_euler = (W - .05, y + .02 * math.sin(k), z), (0, math.pi / 2 if k % 2 else .3, 0)
    box("ChainPost", (W - .035, 3.38, 1.70), (W + .03, 3.62, 1.76), oak, 1, "y")
    place("wooden_lantern_01", (-1.45, 2.35, 0), 30)
    light("CellsLantern", "POINT", (-1.38, 2.28, .45), 48, (1, .58, .26), .05)
    light("CellsFill", "AREA", (0, 1.6, 2.7), 62, (.72, .80, 1.0), 1.0, target=(0, 3.4, .8))
    light("ChainGlow", "SPOT", (.6, 2.4, 2.6), 55, (1, .74, .46), .05, target=(W, 3.5, 1.4)).data.spot_size = math.radians(40)
    for side in (-1, 1):
        light("CellMoon", "AREA", (side * 3.2, 4.2, 2.9), 40, (.50, .64, 1.0), .5, target=(side * 3, 4.2, 0))
    kit.sky("rogland_moonlit_night", .02)


BUILD = {"porch": porch, "dawn": lambda: porch(True), "lobby": lobby, "tower": tower, "court": court, "cells": cells}
LOOKS = {"porch": ((0, 0, 1.6), (0, -30, -4), (8, -5, 4), (-5, -1.5, 1.2)), "dawn": ((0, -30, -4), (3.2, 0, 1.0)), "lobby": ((0, 7, 1.5), (-4, 4.6, 1.5), (4, 3.2, 1.3), (0, 0, 1.4)),
         "tower": ((0, 2.6, 1.4), (2.6, .1, .9), (-2.6, 0, 1.5), (0, -2.6, .9)), "court": ((0, 5, 1.6), (-5, .3, 1.6), (5, 1.5, 1.4), (1.6, -4, 1.0)), "cells": ((0, 9, 1.5), (2, 3.5, 1.3), (-2, 4, 1.3), (0, -1, 1.3))}
PAPERS = {"tunes": (("tunes", 0, 0, .62, .42, 0),), "signals": (("signals", 0, 0, .44, .337, -2),), "ways": (("ways", 0, 0, .46, .33, 1),)}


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
        pick.seed(47)
        BUILD[name]()
        finish_lights()
        if mode == "phones":
            light("PhoneGlow", "AREA", (2.35, 3.05, 2.0), 26, (1, .76, .50), .35, target=(3.06, 2.42, 1.13))
            phones.close_up("phone_inn", (2.55, 2.62, 1.50), (3.06, 2.42, 1.13), 32)
            continue
        final = mode == "pano"
        kit.cycles({"preview": 16, "draft": 32, "pano": 80}[mode])
        for key, eye in places.items():
            if mode == "preview":
                for index, look in enumerate(LOOKS[name]):
                    kit.camera(eye, look, 19)
                    kit.render(os.path.join(kit.WORK, "previews", f"inn_{name}_{index}.png"), 768, 432)
                continue
            kit.camera(eye, panorama=True)
            kit.render(os.path.join(kit.WORK, "final" if final else "draft", f"inn_{key}.png"), 8192 if final else 2048, 4096 if final else 1024)
    print("ROOM_OK", mode)


if __name__ == "__main__":
    main()
