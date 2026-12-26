"""Builds a cast member with MPFB and renders close-up previews.

blender -b --python tools/blender/character.py -- lena
"""
import glob
import importlib
import math
import os
import sys

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
WORK = os.path.join(ROOT, "tools", "_work")

CAST = {
    "lena": {
        "macro": {"gender": 0.0, "age": 0.56, "muscle": 0.42, "weight": 0.40, "proportions": 0.75, "height": 0.55,
                  "cupsize": 0.5, "firmness": 0.6, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.75, "head/head-fat-decr": 0.15, "nose/nose-scale-horiz-decr": 0.45, "nose/nose-point-up": 0.35,
                    "nose/nose-point-width-decr": 0.3, "nose/nose-hump-decr": 0.3, "mouth/mouth-angles-up": 0.45, "mouth/mouth-scale-horiz-incr": 0.2,
                    "mouth/mouth-upperlip-volume-incr": 0.2, "cheek/l-cheek-bones-incr": 0.5, "cheek/r-cheek-bones-incr": 0.5,
                    "chin/chin-width-decr": 0.4, "eyes/l-eye-scale-incr": 0.3, "eyes/r-eye-scale-incr": 0.3,
                    "eyebrows/eyebrows-trans-up": 0.4, "eyebrows/eyebrows-angle-down": 0.25},        "skin": "toigo_light_skin_with_natural_makeup",
        "hair": "elvs_adrienne_hair",
        "hair_tint": (0.095, 0.030, 0.015),
        "eyebrows": "eyebrow009",
        "clothes": ["punkduck_sleeveless_shirt", "punkduck_female_short_jeans", "toigo_flats"],
        "plaid": "punkduck_sleeveless_shirt",
        "bare_arms": True,
        "brow_tint": (0.52, 0.32, 0.22),
        "barrette": True,
    },
    "tarantella": {
        "macro": {"gender": 0.0, "age": 0.74, "muscle": 0.40, "weight": 0.62, "proportions": 0.55, "height": 0.50,
                  "cupsize": 0.65, "firmness": 0.35, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.4, "nose/nose-hump-incr": 0.45, "nose/nose-scale-vert-incr": 0.3, "mouth/mouth-scale-horiz-incr": 0.35,
                    "mouth/mouth-upperlip-volume-incr": 0.25, "cheek/l-cheek-bones-incr": 0.7, "cheek/r-cheek-bones-incr": 0.7,
                    "chin/chin-jaw-drop-incr": 0.2, "eyebrows/eyebrows-angle-down": 0.05, "eyebrows/eyebrows-trans-up": 0.4},
        "skin": "toigo_light_skin_female_with_violet_makeup",
        "hair": "elvs_50s_updo",
        "hair_tint": (0.030, 0.020, 0.022),
        "eyes": "green",
        "eyebrows": "eyebrow003",
        "brow_tint": (0.16, 0.11, 0.10),
        "clothes": ["mindfront_kimono", "toigo_flats"],
        "dye": {"mindfront_kimono": (0.105, 0.008, 0.022)},
        "earrings": 0.021,
        "bare_arms": True,
        "sleeved": True,
    },
    "bess": {
        "macro": {"gender": 0.0, "age": 0.44, "muscle": 0.38, "weight": 0.56, "proportions": 0.75, "height": 0.48,
                  "cupsize": 0.55, "firmness": 0.7, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-round": 0.55, "nose/nose-scale-horiz-decr": 0.3, "nose/nose-point-up": 0.55, "nose/nose-hump-decr": 0.4,
                    "mouth/mouth-angles-up": 0.4, "mouth/mouth-upperlip-volume-incr": 0.35, "mouth/mouth-lowerlip-volume-incr": 0.3,
                    "eyes/l-eye-scale-incr": 0.55, "eyes/r-eye-scale-incr": 0.55, "eyebrows/eyebrows-trans-up": 0.5, "eyebrows/eyebrows-angle-down": 0.2},
        "skin": "toigo_light_skin_with_natural_makeup",
        "hair": "elvs_wavy_bob",
        "hair_tint": (0.30, 0.175, 0.062),
        "hair_gain": 9.0,
        "eyes": "blue",
        "eyebrows": "mindfront_eyebrows_01",
        "brow_tint": (0.50, 0.37, 0.22),
        "clothes": ["toigo_camisole_dress_with_full_skirt", "toigo_flats"],
        "earrings": 0.006,
        "bare_arms": True,
    },
    "george": {
        "macro": {"gender": 0.0, "age": 0.45, "muscle": 0.62, "weight": 0.40, "proportions": 0.65, "height": 0.62,
                  "cupsize": 0.35, "firmness": 0.7, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.4, "nose/nose-scale-horiz-decr": 0.25, "chin/chin-width-incr": 0.2, "chin/chin-jaw-drop-incr": 0.15,
                    "mouth/mouth-scale-horiz-incr": 0.2, "cheek/l-cheek-bones-incr": 0.6, "cheek/r-cheek-bones-incr": 0.6,
                    "eyebrows/eyebrows-trans-up": 0.25},
        "skin": "toigo_light_skin_female_freckles",
        "hair": "short02",
        "hair_tint": (0.040, 0.022, 0.014),
        "eyes": "brownlight",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.20, 0.13, 0.09),
        "clothes": ["toigo_fisherman_sweater", "toigo_wool_pants", "toigo_flats"],
        "dye": {"toigo_fisherman_sweater": (0.62, 0.40, 0.12)},
        "plain_shoes": (0.13, 0.060, 0.028),
    },
    "ned": {
        "macro": {"gender": 1.0, "age": 0.48, "muscle": 0.62, "weight": 0.44, "proportions": 0.75, "height": 0.56,
                  "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-rectangular": 0.3, "chin/chin-jaw-drop-incr": 0.15, "chin/chin-width-incr": 0.25, "mouth/mouth-angles-up": 0.35, "nose/nose-hump-decr": 0.2,
                    "eyebrows/eyebrows-trans-up": 0.3, "eyes/l-eye-scale-incr": 0.2, "eyes/r-eye-scale-incr": 0.2},
        "skin": "young_caucasian_male",
        "hair": "short02",
        "hair_tint": (0.062, 0.030, 0.014),
        "hair_gain": 1.7,
        "eyes": "brown",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.24, 0.16, 0.10),
        "clothes": ["male_casualsuit01", "shoes01"],
        "jacket": (0.40, 0.265, 0.125),
    },
    "burt": {
        "macro": {"gender": 1.0, "age": 0.48, "muscle": 0.80, "weight": 0.62, "proportions": 0.55, "height": 0.62,
                  "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-square": 0.55, "chin/chin-width-incr": 0.5, "neck/neck-scale-horiz-incr": 0.4, "nose/nose-scale-horiz-incr": 0.35, "mouth/mouth-angles-up": 0.25,
                    "eyebrows/eyebrows-trans-up": 0.35, "head/head-fat-incr": 0.2},
        "skin": "young_caucasian_male2",
        "hair": "short01",
        "hair_tint": (0.30, 0.18, 0.075),
        "hair_gain": 2.6,
        "eyes": "blue",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.42, 0.29, 0.17),
        "clothes": ["toigo_fisherman_sweater", "male_casualsuit02", "shoes04"],
        "dye": {"toigo_fisherman_sweater": (0.11, 0.010, 0.016)},
        "trousers": (0.060, 0.056, 0.054),
        "rollneck": (0.11, 0.010, 0.016),
    },
    "dave": {
        "macro": {"gender": 1.0, "age": 0.46, "muscle": 0.48, "weight": 0.36, "proportions": 0.65, "height": 0.52,
                  "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.5, "nose/nose-point-up": 0.35, "nose/nose-scale-vert-incr": 0.2, "mouth/mouth-scale-horiz-incr": 0.45, "mouth/mouth-angles-up": 0.5,
                    "chin/chin-width-decr": 0.25, "eyebrows/eyebrows-trans-up": 0.45, "ears/l-ear-scale-incr": 0.3, "ears/r-ear-scale-incr": 0.3},
        "skin": "toigo_light_skin_male_freckles",
        "hair": "culturalibre_hair_02",
        "hair_tint": (0.21, 0.070, 0.022),
        "hair_gain": 2.0,
        "eyes": "green",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.40, 0.21, 0.11),
        "clothes": ["male_casualsuit03", "shoes05"],
    },
    "helen": {
        "macro": {"gender": 0.0, "age": 0.47, "muscle": 0.42, "weight": 0.46, "proportions": 0.75, "height": 0.54,
                  "cupsize": 0.45, "firmness": 0.7, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.6, "nose/nose-scale-horiz-decr": 0.35, "nose/nose-hump-decr": 0.2, "mouth/mouth-scale-horiz-incr": 0.3, "mouth/mouth-angles-up": 0.3,
                    "chin/chin-width-decr": 0.2, "cheek/l-cheek-bones-incr": 0.4, "cheek/r-cheek-bones-incr": 0.4, "eyebrows/eyebrows-trans-up": 0.35, "eyes/l-eye-scale-incr": 0.25, "eyes/r-eye-scale-incr": 0.25},
        "skin": "toigo_light_skin_with_natural_makeup",
        "hair": "elvs_wavy_bob",
        "hair_tint": (0.018, 0.012, 0.013),
        "hair_gain": .8,
        "eyes": "brownlight",
        "eyebrows": "eyebrow009",
        "brow_tint": (0.30, 0.19, 0.12),
        "clothes": ["toigo_shift_dress", "toigo_basic_tucked_t-shirt", "toigo_flats"],
        "solid": {"toigo_shift_dress": (0.150, 0.070, 0.330), "toigo_basic_tucked_t-shirt": (0.150, 0.070, 0.330)},
        "ease": {"toigo_shift_dress": .013, "toigo_basic_tucked_t-shirt": .006},
        "bare_arms": True,
        "collar": (0.165, 0.080, 0.355),
        "bow": (0.030, 0.130, 0.260),
        "plain_shoes": (0.030, 0.022, 0.040),
        "earrings": 0.006,
    },
    "jim": {
        "macro": {"gender": 1.0, "age": 0.52, "muscle": 0.46, "weight": 0.42, "proportions": 0.6, "height": 0.60,
                  "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.4, "nose/nose-scale-vert-incr": 0.35, "nose/nose-hump-incr": 0.15, "chin/chin-jaw-drop-incr": 0.25, "mouth/mouth-scale-horiz-decr": 0.15,
                    "eyebrows/eyebrows-trans-up": 0.35, "ears/l-ear-scale-incr": 0.2, "ears/r-ear-scale-incr": 0.2},
        "skin": "young_caucasian_male",
        "hair": "short02",
        "hair_tint": (0.050, 0.030, 0.020),
        "hair_gain": 1.6,
        "eyes": "green",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.20, 0.14, 0.10),
        "clothes": ["male_elegantsuit01", "spamrakuen_tbm_glasses_frames_01", "shoes04"],
        "tweed": (0.135, 0.085, 0.048),
    },
    "elias": {
        "macro": {"gender": 1.0, "age": 1.0, "muscle": 0.18, "weight": 0.46, "proportions": 0.35, "height": 0.42,
                  "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-age-incr": 0.8, "head/head-oval": 0.35, "head/head-round": 0.2, "torso/torso-scale-horiz-decr": 0.25, "nose/nose-scale-vert-incr": 0.35, "nose/nose-point-down": 0.2, "mouth/mouth-angles-up": 0.45, "chin/chin-width-decr": 0.25,
                    "eyebrows/eyebrows-trans-up": 0.35, "ears/l-ear-scale-incr": 0.4, "ears/r-ear-scale-incr": 0.4, "cheek/l-cheek-bones-incr": 0.35, "cheek/r-cheek-bones-incr": 0.35},
        "skin": "old_caucasian_male",
        "hair": "short02",
        "hair_tint": (0.80, 0.78, 0.74),
        "hair_gain": 2.6,
        "eyes": "blue",
        "eyebrows": "eyebrow001",
        "brow_tint": (0.62, 0.60, 0.56),
        "clothes": ["toigo_suit_with_jacket_and_bowtie", "spamrakuen_tbm_glasses_frames_01", "shoes04"],
    },
}

def dyn(suffix, key):
    for name in list(sys.modules):
        if name.endswith(suffix):
            return getattr(importlib.import_module(name), key)
    raise ValueError(suffix)


HumanService = dyn("mpfb.services.humanservice", "HumanService")
FaceService = dyn("mpfb.services.faceservice", "FaceService")
TargetService = dyn("mpfb.services.targetservice", "TargetService")
LocationService = dyn("mpfb.services.locationservice", "LocationService")


def asset(sub, name, ext="mhclo"):
    hits = glob.glob(os.path.join(LocationService.get_user_data(), sub, "**", f"{name}.{ext}"), recursive=True)
    if not hits:
        raise FileNotFoundError(f"{sub}/{name}.{ext}")
    return hits[0]


def rotate_bone(rig, name, axis, degrees):
    """Rotates a pose bone about a world axis, pivoting on its own head."""
    bone = rig.pose.bones[name]
    pivot = bone.head.copy()
    turn = Matrix.Translation(pivot) @ Matrix.Rotation(math.radians(degrees), 4, axis) @ Matrix.Translation(-pivot)
    bone.matrix = turn @ bone.matrix
    bpy.context.view_layer.update()


def tint(obj, colour, gain=1.0):
    for slot in obj.material_slots:
        nodes, links = slot.material.node_tree.nodes, slot.material.node_tree.links
        for shader in [n for n in nodes if n.type == "BSDF_PRINCIPLED"]:
            base = shader.inputs["Base Color"]
            if base.is_linked:
                source = base.links[0].from_socket
                grey = nodes.new("ShaderNodeRGBToBW")
                ramp = nodes.new("ShaderNodeValToRGB")
                ramp.color_ramp.elements[0].color = (*[c * 0.12 for c in colour], 1)
                ramp.color_ramp.elements[1].color = (*[min(1, c * 2.6) for c in colour], 1)
                ramp.color_ramp.elements[1].position = 0.75 / gain
                links.new(source, grey.inputs[0])
                links.new(grey.outputs[0], ramp.inputs[0])
                links.new(ramp.outputs[0], base)
            shader.inputs["Roughness"].default_value = 0.42


def barrette(body, rig, hair):
    """A small silver clip on the swept-back side of the hair, moving with the head."""
    from mathutils.bvhtree import BVHTree
    head = rig.matrix_world @ rig.data.bones["head"].head_local
    graph = bpy.context.evaluated_depsgraph_get()
    tree = BVHTree.FromObject(hair, graph)
    into = hair.matrix_world.inverted()

    def touch(px, py):
        """Finds the hair surface seen at a pixel of the 900x1000 portrait preview."""
        eye = head + Vector((-0.30, -1.55, 0.08))
        turn = (head + Vector((0.02, 0, 0.03)) - eye).to_track_quat("-Z", "Y")
        ray = turn @ Vector(((px - 450) * .036 / 1000, (500 - py) * .036 / 1000, -.105))
        hit = tree.ray_cast(into @ eye, (into.to_3x3() @ ray).normalized())[0]
        return hair.matrix_world @ hit if hit else None

    rim = [p for p in (touch(288 + 38 * math.cos(a), 330 + 30 * math.sin(a)) for a in [i * math.tau / 16 for i in range(16)]) if p]
    near = min((p - head - Vector((-.3, -1.55, .08))).length for p in rim)
    rim = [p for p in rim if (p - head - Vector((-.3, -1.55, .08))).length < near + .035]
    spot = sum(rim, Vector()) / len(rim)
    print("CLIP", len(rim), [round(c, 3) for c in spot - head])
    normal = sum(((p - spot).cross(q - spot) for p, q in zip(rim, rim[1:])), Vector()).normalized()
    if normal.dot(Vector((-.3, -1.55, .08))) < 0:
        normal = -normal
    along = Vector((.55, 0, -.75))
    along = (along - normal * normal.dot(along)).normalized()
    across = normal.cross(along)
    loops = hair.data.uv_layers.active.data
    closest = min(hair.data.loops, key=lambda l: ((hair.matrix_world @ hair.data.vertices[l.vertex_index].co) - rim[0]).length)
    texel = loops[closest.index].uv.copy()
    fill = bpy.data.meshes.new("fill")
    fill.from_pydata([into @ (spot + along * .034 * math.cos(i * math.tau / 20) + across * .026 * math.sin(i * math.tau / 20) - normal * .006) for i in range(20)], [], [tuple(range(20))])
    layer = fill.uv_layers.new(name=hair.data.uv_layers.active.name)
    for i, loop in enumerate(fill.loops):
        layer.data[i].uv = texel + Vector((.004 * math.cos(i * math.tau / 20), .004 * math.sin(i * math.tau / 20)))
    for slot in hair.data.materials:
        fill.materials.append(slot)
    patch = bpy.data.objects.new("fill", fill)
    patch.matrix_world = hair.matrix_world
    bpy.context.collection.objects.link(patch)
    patch.vertex_groups.new(name="head").add(list(range(20)), 1.0, "REPLACE")
    bpy.ops.object.select_all(action="DESELECT")
    patch.select_set(True)
    hair.select_set(True)
    bpy.context.view_layer.objects.active = hair
    bpy.ops.object.join()
    side = normal.cross(along)
    verts, faces = [], []
    for i in range(9):
        t = i / 8 - .5
        half = .0062 * (1 - (2 * t) ** 4) + .0008
        for a, b in ((-half, .001), (-half * .6, .0042), (half * .6, .0042), (half, .001)):
            verts.append(spot + along * t * .058 + side * a + normal * (b + .0035 - .010 * t * t * 4 * .4))
    for i in range(8):
        for j in range(4):
            k = (j + 1) % 4
            faces.append((4 * i + j, 4 * i + k, 4 * i + 4 + k, 4 * i + 4 + j))
    mesh = bpy.data.meshes.new("barrette")
    mesh.from_pydata(verts, [], faces)
    mesh.uv_layers.new(name="UVMap")
    metal = bpy.data.materials.new("barrette")
    metal.use_nodes = True
    shader = next(n for n in metal.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value, shader.inputs["Metallic"].default_value, shader.inputs["Roughness"].default_value = (.8, .78, .74, 1), 1, .25
    mesh.materials.append(metal)
    clip = bpy.data.objects.new("Human.barrette", mesh)
    bpy.context.collection.objects.link(clip)
    clip.vertex_groups.new(name="head").add(list(range(len(verts))), 1.0, "REPLACE")
    clip.parent = rig
    clip.modifiers.new("Armature", "ARMATURE").object = rig


def plaid(obj, size=2048, check=.031):
    """Weaves a red, blue and cream check into a garment's texture, following the body rather than the UV seams."""
    import numpy as np
    mesh = obj.data
    points = np.array([v.co[:] for v in mesh.vertices])
    centre = (points.min(0) + points.max(0)) / 2
    radius = np.hypot(points[:, 0] - centre[0], points[:, 1] - centre[1]).mean()
    place = np.zeros((size, size, 3))
    known = np.zeros((size, size), bool)
    layer = mesh.uv_layers.active.data
    mesh.calc_loop_triangles()
    for triangle in mesh.loop_triangles:
        uv = np.array([layer[i].uv[:] for i in triangle.loops]) % 1.00001 * size
        world = points[list(triangle.vertices)]
        low, high = np.floor(uv.min(0) - 2).astype(int).clip(0, size - 1), np.ceil(uv.max(0) + 2).astype(int).clip(0, size - 1)
        (ax, ay), (bx, by), (cx, cy) = uv
        area = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(area) < 1e-9:
            continue
        xs, ys = np.meshgrid(np.arange(low[0], high[0] + 1) + .5, np.arange(low[1], high[1] + 1) + .5)
        wa = ((by - cy) * (xs - cx) + (cx - bx) * (ys - cy)) / area
        wb = ((cy - ay) * (xs - cx) + (ax - cx) * (ys - cy)) / area
        slack = 2.5 / max(1.0, abs(area) ** .5)
        inside = (wa > -slack) & (wb > -slack) & (wa + wb < 1 + slack)
        rows, cols = ys[inside].astype(int), xs[inside].astype(int)
        place[rows, cols] = wa[inside, None] * world[0] + wb[inside, None] * world[1] + (1 - wa - wb)[inside, None] * world[2]
        known[rows, cols] = True
    x, y, z = (place[..., i] - centre[i] for i in range(3))
    across = np.arctan2(x, -y) * radius / check + .5
    up = z / check
    def stripe(v):
        return np.clip((np.abs((v / 2) % 1 - .5) - .25) * 2 * check * 2000 / 6 + .5, 0, 1)[..., None]
    cream, red, blue = np.array((.92, .88, .79)), np.array((.76, .12, .10)), np.array((.10, .24, .50))
    warp = cream + (red - cream) * stripe(across)
    weft = cream + (blue - cream) * stripe(up)
    cloth = np.sqrt(warp * weft)
    thread = 1 + .035 * np.sin(across * 2 * math.pi * 9)[..., None] * np.sin(up * 2 * math.pi * 9)[..., None]
    cloth = np.where(known[..., None], cloth * thread, cream)
    image = bpy.data.images.new("plaid", size, size)
    image.pixels.foreach_set(np.concatenate([cloth, np.ones((size, size, 1))], -1).astype(np.float32).ravel())
    image.pack()
    for slot in obj.material_slots:
        tree = slot.material.node_tree
        for shader in [n for n in tree.nodes if n.type == "BSDF_PRINCIPLED"]:
            node = tree.nodes.new("ShaderNodeTexImage")
            node.image = image
            tree.links.new(node.outputs[0], shader.inputs["Base Color"])


def dye(obj, colour):
    """Recolours a garment while keeping its weave, folds and trim shading."""
    import numpy as np
    for slot in obj.material_slots:
        tree = slot.material.node_tree
        for shader in [n for n in tree.nodes if n.type == "BSDF_PRINCIPLED"]:
            queue = [l.from_node for l in shader.inputs["Base Color"].links]
            while queue and queue[0].type != "TEX_IMAGE":
                queue += [l.from_node for i in queue.pop(0).inputs for l in i.links]
            if not queue:
                continue
            source = queue[0].image
            pixels = np.empty(len(source.pixels), dtype=np.float32)
            source.pixels.foreach_get(pixels)
            pixels = pixels.reshape(-1, 4)
            grey = pixels[:, :3] @ np.array([.2126, .7152, .0722], dtype=np.float32)
            shade = np.clip(grey / max(.05, np.median(grey[pixels[:, 3] > .5])), 0, 1.9)[:, None]
            pixels[:, :3] = np.clip(np.power(np.array(colour), 1 / 2.2) * shade, 0, 1)
            image = bpy.data.images.new("dyed", *source.size)
            image.pixels.foreach_set(pixels.ravel())
            image.pack()
            node = tree.nodes.new("ShaderNodeTexImage")
            node.image = image
            tree.links.new(node.outputs[0], shader.inputs["Base Color"])


def earrings(body, rig, radius):
    """Gold hoops, or small studs, hung from the ear lobes and moving with the head."""
    head = rig.matrix_world @ rig.data.bones["head"].head_local
    group = body.vertex_groups["head"].index
    blocks = body.data.shape_keys.key_blocks
    skin = body.vertex_groups["body"].index if "body" in body.vertex_groups else None
    points = []
    for vertex in body.data.vertices:
        owners = {g.group: g.weight for g in vertex.groups}
        if owners.get(group, 0) < .5 or (skin is not None and skin not in owners):
            continue
        co = blocks[0].data[vertex.index].co.copy()
        for block in blocks[1:]:
            if block.value:
                co += (block.data[vertex.index].co - blocks[0].data[vertex.index].co) * block.value
        points.append(body.matrix_world @ co)
    metal = bpy.data.materials.new("earrings")
    metal.use_nodes = True
    shader = next(n for n in metal.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value, shader.inputs["Metallic"].default_value, shader.inputs["Roughness"].default_value = (.85, .58, .20, 1), 1, .22
    verts, faces = [], []
    for sign in (-1, 1):
        side = [p for p in points if (p.x - head.x) * sign > 0 and p.z > head.z - .01]
        widest = max(side, key=lambda p: p.x * sign)
        ear = [p for p in side if abs(p.x) > abs(widest.x) - .022 and abs(p.y - widest.y) < .03 and abs(p.z - widest.z) < .06]
        lobe = min(ear, key=lambda p: p.z)
        print("LOBE", sign, [round(c, 3) for c in lobe - head])
        tube = .0016 if radius > .01 else radius * .55
        centre = lobe + Vector((sign * .003, 0, -radius * .85 + .004))
        start, big, small = len(verts), 28, 8
        for i in range(big):
            a = math.tau * i / big
            for j in range(small):
                b = math.tau * j / small
                r = radius + tube * math.cos(b)
                verts.append(centre + Vector((tube * math.sin(b), r * math.sin(a), r * math.cos(a))))
        for i in range(big):
            for j in range(small):
                k, l = (i + 1) % big, (j + 1) % small
                faces.append((start + i * small + j, start + i * small + l, start + k * small + l, start + k * small + j))
    mesh = bpy.data.meshes.new("earrings")
    mesh.from_pydata(verts, [], faces)
    mesh.uv_layers.new(name="UVMap")
    mesh.materials.append(metal)
    pair = bpy.data.objects.new("Human.earrings", mesh)
    bpy.context.collection.objects.link(pair)
    pair.vertex_groups.new(name="head").add(list(range(len(verts))), 1.0, "REPLACE")
    pair.parent = rig
    pair.modifiers.new("Armature", "ARMATURE").object = rig


def build(key, skin_type="ENHANCED_SSS"):
    spec = CAST[key]
    macro = TargetService.get_default_macro_info_dict()
    macro.update(spec["macro"])
    body = HumanService.create_human(macro_detail_dict=macro)
    for path, weight in spec["targets"].items():
        TargetService.load_target(body, os.path.join(LocationService.get_mpfb_data("targets"), path + ".target.gz"), weight=weight)
    HumanService.set_character_skin(asset("skins", spec["skin"], "mhmat"), body, skin_type=skin_type)
    rig = HumanService.add_builtin_rig(body, "game_engine")
    parts = [("eyes", "low-poly" if skin_type == "GAMEENGINE" else "high-poly", "Eyes"), ("teeth", "teeth_base", "Teeth"), ("tongue", "tongue01", "Tongue"),
             ("eyebrows", spec["eyebrows"], "Eyebrows"), ("eyelashes", "eyelashes02", "Eyelashes"), ("hair", spec["hair"], "Hair")]
    parts += [("clothes", name, "Clothes") for name in spec["clothes"]]
    garments = []
    for sub, name, kind in parts:
        obj = HumanService.add_mhclo_asset(asset(sub, name), body, asset_type=kind, material_type="GAMEENGINE" if skin_type == "GAMEENGINE" else "MAKESKIN")
        if kind == "Hair" and "hair_tint" in spec and obj:
            tint(obj, spec["hair_tint"], spec.get("hair_gain", 1.0))
        if name == spec.get("plaid"):
            plaid(obj)
        if name in spec.get("dye", {}):
            dye(obj, spec["dye"][name])
        if kind == "Eyes" and "eyes" in spec:
            iris = bpy.data.images.load(asset("eyes", spec["eyes"] + "_eye", "png"))
            for slot in obj.material_slots:
                for node in slot.material.node_tree.nodes:
                    if node.type == "TEX_IMAGE":
                        node.image = iris
        if kind == "Clothes":
            if "trousers" in spec and name == "male_casualsuit02":
                import tailor
                tailor.trousers_only(obj, spec["trousers"])
                obj["trousers"] = True
            if name in spec.get("solid", {}):
                import tailor
                obj.data.materials.clear()
                obj.data.materials.append(tailor.cotton(spec["solid"][name]))
                tailor.ease(obj, spec["ease"][name])
            if "tweed" in spec and "suit" in name:
                import tailor
                tailor.tweed(obj, spec["tweed"])
            if "plain_shoes" in spec and name.endswith("flats"):
                import tailor
                obj.data.materials.clear()
                obj.data.materials.append(tailor.leather(spec["plain_shoes"]))
            if name == spec.get("skirt"):
                obj["trousers"] = True
            garments.append(obj)
    bpy.context.view_layer.update()
    if "jacket" in spec:
        import tailor
        source = HumanService.add_mhclo_asset(asset("clothes", "male_casualsuit02"), body, asset_type="Clothes", material_type="GAMEENGINE" if skin_type == "GAMEENGINE" else "MAKESKIN")
        bpy.context.view_layer.update()
        garments = [tailor.jacket(source, body, rig, spec["jacket"], (.2, .2, .2))[0]] + garments
    if "skirt" in spec:
        import tailor
        tailor.skirt_only(next(g for g in garments if "trousers" in g), garments[0])
    if "trousers" in spec:
        import tailor
        tailor.tuck(next(g for g in garments if "trousers" in g), garments[0])
    if "collar" in spec:
        import tailor
        tailor.collar_and_bow(body, rig, garments[0], spec["collar"], spec["bow"])
    if "rollneck" in spec:
        import tailor
        tailor.turtleneck(body, rig, spec["rollneck"])
    bpy.context.view_layer.update()
    fit_layers(body, garments, spec.get("bare_arms", False))
    FaceService.load_targets(body, load_microsoft_visemes=False, load_meta_visemes=True, load_arkit_faceunits=True)
    FaceService.interpolate_targets(body)
    rig = rig or next(o for o in bpy.data.objects if o.type == "ARMATURE")
    if spec.get("barrette"):
        barrette(body, rig, next(o for o in bpy.data.objects if o.name.endswith(spec["hair"])))
    if spec.get("earrings"):
        earrings(body, rig, spec["earrings"])
    return body, rig


def fit_layers(body, garments, bare_arms=False):
    """Drops skin and under-layers hidden by clothing so nothing can clip through in any pose.

    Garments are listed outermost first.
    """
    from mathutils.bvhtree import BVHTree
    graph = bpy.context.evaluated_depsgraph_get()

    def surface(obj):
        evaluated = obj.evaluated_get(graph)
        mesh = evaluated.to_mesh()
        tree = BVHTree.FromPolygons([obj.matrix_world @ v.co for v in mesh.vertices], [p.vertices[:] for p in mesh.polygons])
        evaluated.to_mesh_clear()
        return tree

    def hide(obj, trees, reach, inset, under=None):
        group = obj.vertex_groups.new(name="covered")
        coords = obj.data.shape_keys.key_blocks if obj.data.shape_keys else None
        mixed = [v.co.copy() for v in obj.data.vertices]
        if coords:
            basis = coords[0]
            mixed = [basis.data[i].co.copy() for i in range(len(mixed))]
            for block in coords[1:]:
                if block.value:
                    for i, point in enumerate(block.data):
                        mixed[i] += (point.co - basis.data[i].co) * block.value
        covered = set()
        for i, co in enumerate(mixed):
            place = obj.matrix_world @ co
            if any(tree.find_nearest(place, reach)[0] is not None for tree in trees) or under and under(place):
                covered.add(i)
        near = {i: set() for i in range(len(mixed))}
        for edge in obj.data.edges:
            a, b = edge.vertices
            near[a].add(b)
            near[b].add(a)
        exposed = {g.index for g in obj.vertex_groups if g.name.startswith(("neck", "head", "hand", "foot", "ball") + (("upperarm", "lowerarm", "pelvis", "spine_01") if bare_arms else ()))}
        covered -= {v.index for v in obj.data.vertices if any(g.group in exposed and g.weight > 0.02 for g in v.groups) and not (under and under(obj.matrix_world @ mixed[v.index]))}
        if under and obj == body:
            collar = max((obj.matrix_world @ p).z for p in (mixed[v.index] for v in obj.data.vertices if any(g.group in exposed and obj.vertex_groups[g.group].name.startswith("neck") and g.weight > .5 for g in v.groups))) - .22
            covered -= {i for i, p in enumerate(mixed) if abs(p.x) < .05 and p.y < 0 and (obj.matrix_world @ p).z > collar}
        for _ in range(inset):
            covered = {i for i in covered if near[i] <= covered}
        group.add(list(covered), 1.0, "REPLACE")
        mask = obj.modifiers.new("HideCovered", "MASK")
        mask.vertex_group, mask.invert_vertex_group = "covered", True
        print("COVERED", obj.name, len(covered), "of", len(mixed))

    trees = [surface(g) for g in garments]
    under = None
    if "waist" in garments[0]:
        # An open jacket hides sleeves, sides and back, but never the shirt front or the trousers
        jacket, waist = trees.pop(0), garments.pop(0)["waist"]

        def under(p):
            return p.z > waist + .02 and (abs(p.x) > .115 or p.y > .01) and jacket.find_nearest(p, .05)[0] is not None
    hide(body, trees, 0.018 if bare_arms else 0.045, 3 if bare_arms else 2, under and (lambda p: False))
    if under:
        hide(garments[0], [], 0, 1, under)
    for index in range(1, 1 if bare_arms else len(garments)):
        if "trousers" not in garments[index] and "shoe" not in garments[index].name.lower() and "flats" not in garments[index].name.lower():
            hide(garments[index], trees[:index], 0.04, 2)


def set_face(**weights):
    for mesh in [o for o in bpy.data.objects if o.type == "MESH" and o.data.shape_keys]:
        for block in mesh.data.shape_keys.key_blocks:
            if block.name.startswith("viseme_") or block.name in FACE_UNITS:
                block.value = weights.get(block.name, 0.0)


FACE_UNITS = set()


def pose_standing(rig):
    y = Vector((0, 1, 0))
    for side, sign in (("l", 1), ("r", -1)):
        rotate_bone(rig, f"upperarm_{side}", y, 38 * sign)
        rotate_bone(rig, f"lowerarm_{side}", y, 8 * sign)
    rotate_bone(rig, "head", Vector((0, 0, 1)), 5)


def area(name, location, target, size, power, colour):
    light = bpy.data.lights.new(name, "AREA")
    light.size, light.energy, light.color = size, power, colour
    obj = bpy.data.objects.new(name, light)
    bpy.context.collection.objects.link(obj)
    obj.location = location
    obj.rotation_euler = (Vector(target) - Vector(location)).to_track_quat("-Z", "Y").to_euler()


def use_gpu(scene):
    if os.environ.get("TI_CPU"):
        return
    prefs = bpy.context.preferences.addons["cycles"].preferences
    for backend in ("CUDA",):  # OptiX lists the GPU but fails on driver 526.47
        try:
            prefs.compute_device_type = backend
            prefs.get_devices()
            for device in prefs.devices:
                device.use = device.type == backend
            scene.cycles.device = "GPU"
            print("DEVICE", backend, [d.name for d in prefs.devices if d.use])
            return
        except TypeError:
            continue


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    key = args[0]
    hair_test = args[1:]
    bpy.ops.wm.read_homefile(use_empty=True)
    body, rig = build(key)
    FACE_UNITS.update(b.name for b in body.data.shape_keys.key_blocks
                      if b.name.startswith(("brow", "eye", "mouth", "jaw", "cheek", "nose", "tongue")) and b.name[-1].isalpha() and "-" not in b.name)
    print("KEYS", len(body.data.shape_keys.key_blocks), "UNITS", len(FACE_UNITS))
    print("BONES", " ".join(b.name for b in rig.data.bones)[:900])
    pose_standing(rig)

    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    use_gpu(scene)
    scene.cycles.samples = 64
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = 900, 1000
    scene.view_settings.view_transform = "AgX"
    world = bpy.data.worlds.new("World")
    scene.world = world
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.05, 0.06, 0.07, 1)

    head = rig.matrix_world @ rig.pose.bones["head"].head
    chest = head - Vector((0, 0, 0.16))
    area("Key", head + Vector((-1.3, -1.5, 0.7)), head, 0.9, 55, (1.0, 0.80, 0.58))
    area("Fill", head + Vector((1.6, -1.2, 0.1)), head, 1.4, 18, (0.62, 0.76, 1.0))
    area("Rim", head + Vector((0.9, 1.4, 0.8)), head, 0.7, 60, (1.0, 0.72, 0.45))
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    bpy.context.collection.objects.link(camera)
    camera.data.lens = 105
    camera.location = head + Vector((-0.30, -1.55, 0.08))
    camera.rotation_euler = (head + Vector((0.02, 0, 0.03)) - camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = camera

    os.makedirs(os.path.join(WORK, "previews"), exist_ok=True)
    faces = {
        "neutral": {"mouthSmileLeft": 0.15, "mouthSmileRight": 0.15},
        "speak": {"viseme_aa": 0.8, "browInnerUp": 0.45},
        "blink": {"eyeBlinkLeft": 1.0, "eyeBlinkRight": 1.0},
    }
    if hair_test:
        scene.cycles.samples = 40
        scene.render.resolution_x, scene.render.resolution_y = 450, 450
        camera.data.lens = 62
        for style in hair_test:
            for old in [o for o in bpy.data.objects if o.name.endswith(tuple(hair_test + [CAST[key]["hair"]]))]:
                bpy.data.objects.remove(old)
            tint(HumanService.add_mhclo_asset(asset("hair", style), body, asset_type="Hair"), CAST[key]["hair_tint"], CAST[key].get("hair_gain", 1.0))
            scene.render.filepath = os.path.join(WORK, "previews", f"hair_{style}.png")
            bpy.ops.render.render(write_still=True)
        print("CHARACTER_OK hair", [o.name for o in bpy.data.objects])
        return
    for name, weights in faces.items():
        set_face(**weights)
        scene.render.filepath = os.path.join(WORK, "previews", f"{key}_{name}.png")
        bpy.ops.render.render(write_still=True)
    set_face()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(WORK, f"{key}.blend"))
    print("CHARACTER_OK", key)


if "--library" not in sys.argv:
    main()
