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

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
WORK = os.path.join(ROOT, "tools", "_work")

CAST = {
    "lena": {
        "macro": {"gender": 0.0, "age": 0.66, "muscle": 0.45, "weight": 0.56, "proportions": 0.6, "height": 0.5,
                  "cupsize": 0.5, "firmness": 0.45, "race": {"asian": 0.0, "caucasian": 1.0, "african": 0.0}},
        "targets": {"head/head-oval": 0.4, "nose/nose-scale-vert-incr": 0.15, "nose/nose-hump-incr": 0.2,
                    "mouth/mouth-angles-up": 0.25, "cheek/l-cheek-bones-incr": 0.4, "cheek/r-cheek-bones-incr": 0.4,
                    "chin/chin-width-decr": 0.2},
        "skin": "middleage_caucasian_female",
        "hair": "toigo_curled_under_bob_with_bangs",
        "hair_tint": (0.13, 0.055, 0.028),
        "eyebrows": "eyebrow009",
        "clothes": ["toigo_fisherman_sweater", "toigo_wool_pants", "toigo_flats"],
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


def tint(obj, colour):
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
                ramp.color_ramp.elements[1].position = 0.75
                links.new(source, grey.inputs[0])
                links.new(grey.outputs[0], ramp.inputs[0])
                links.new(ramp.outputs[0], base)
            shader.inputs["Roughness"].default_value = 0.42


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
            tint(obj, spec["hair_tint"])
        if kind == "Clothes":
            garments.append(obj)
    bpy.context.view_layer.update()
    fit_layers(body, garments)
    FaceService.load_targets(body, load_microsoft_visemes=False, load_meta_visemes=True, load_arkit_faceunits=True)
    FaceService.interpolate_targets(body)
    rig = rig or next(o for o in bpy.data.objects if o.type == "ARMATURE")
    return body, rig


def fit_layers(body, garments):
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

    def hide(obj, trees, reach, inset):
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
            if any(tree.find_nearest(obj.matrix_world @ co, reach)[0] is not None for tree in trees):
                covered.add(i)
        near = {i: set() for i in range(len(mixed))}
        for edge in obj.data.edges:
            a, b = edge.vertices
            near[a].add(b)
            near[b].add(a)
        exposed = {g.index for g in obj.vertex_groups if g.name.startswith(("neck", "head", "hand", "foot", "ball"))}
        covered -= {v.index for v in obj.data.vertices if any(g.group in exposed and g.weight > 0.02 for g in v.groups)}
        for _ in range(inset):
            covered = {i for i in covered if near[i] <= covered}
        group.add(list(covered), 1.0, "REPLACE")
        mask = obj.modifiers.new("HideCovered", "MASK")
        mask.vertex_group, mask.invert_vertex_group = "covered", True
        print("COVERED", obj.name, len(covered), "of", len(mixed))

    trees = [surface(g) for g in garments]
    hide(body, trees, 0.045, 2)
    for index in range(1, len(garments)):
        if "shoe" not in garments[index].name.lower() and "flats" not in garments[index].name.lower():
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
    scene.cycles.samples = 128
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
    camera.data.lens = 60
    camera.location = chest + Vector((0, -1.65, 0.12))
    camera.rotation_euler = (chest - camera.location).to_track_quat("-Z", "Y").to_euler()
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
        camera.data.lens = 95
        for style in hair_test:
            for old in [o for o in bpy.data.objects if o.name.endswith(tuple(hair_test + [CAST[key]["hair"]]))]:
                bpy.data.objects.remove(old)
            tint(HumanService.add_mhclo_asset(asset("hair", style), body, asset_type="Hair"), CAST[key]["hair_tint"])
            scene.render.filepath = os.path.join(WORK, "previews", f"hair_{style}.png")
            bpy.ops.render.render(write_still=True)
        print("CHARACTER_OK hair")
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
