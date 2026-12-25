"""Exports a cast member to Unity: skinned FBX with speech/expression blendshapes plus baked textures.

blender -b --python tools/blender/export_character.py -- lena
"""
import json
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import numpy as np

sys.argv.append("--library")
import character as cast

UNITY = os.path.join(cast.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Cast")
FACE = ("viseme_", "brow", "eyeBlink", "eyeLook", "eyeSquint", "eyeWide", "mouth", "jaw", "cheek", "nose", "tongue")


def is_face(name):
    return name.startswith(FACE) and "-" not in name


def bake_mesh(obj, delete_groups, sleeved=False):
    """Bakes modelling shape keys, removes hidden vertices and keeps only facial blendshapes."""
    mesh = obj.data
    count = len(mesh.vertices)
    base = np.empty(count * 3)
    faces = {}
    if mesh.shape_keys:
        blocks = mesh.shape_keys.key_blocks
        blocks[0].data.foreach_get("co", base)
        origin = base.copy()
        for block in blocks[1:]:
            data = np.empty(count * 3)
            block.data.foreach_get("co", data)
            if is_face(block.name):
                faces[block.name] = data - origin
            else:
                base += (data - origin) * block.value
        obj.shape_key_clear()
    else:
        mesh.vertices.foreach_get("co", base)
    mesh.vertices.foreach_set("co", base)
    if faces:
        obj.shape_key_add(name="Basis", from_mix=False)
        for name, offset in faces.items():
            if np.abs(offset).max() > 1e-5:
                obj.shape_key_add(name=name, from_mix=False).data.foreach_set("co", base + offset)
    for modifier in list(obj.modifiers):
        if modifier.type != "ARMATURE":
            obj.modifiers.remove(modifier)
    doomed = {g.index for g in obj.vertex_groups if g.name in delete_groups}
    upper_arms = {g.index for g in obj.vertex_groups if sleeved and g.name.startswith("upperarm")}
    for vertex in mesh.vertices:
        vertex.select = any(g.group in doomed and g.weight > 0.5 or g.group in upper_arms and g.weight > 0.6 for g in vertex.groups)
    for polygon in mesh.polygons:
        polygon.select = False
        polygon.use_smooth = True
    for edge in mesh.edges:
        edge.select = False
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.context.tool_settings.mesh_select_mode = (True, False, False)
    bpy.ops.mesh.delete(type="VERT")
    bpy.ops.object.mode_set(mode="OBJECT")


def find_image(material, socket):
    """Walks back from a shader input to the first image that feeds it."""
    shader = next((n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    if shader is None or not shader.inputs[socket].is_linked:
        return None
    queue = [shader.inputs[socket].links[0].from_node]
    while queue:
        node = queue.pop(0)
        if node.type == "TEX_IMAGE" and node.image:
            return node.image
        queue += [link.from_node for i in node.inputs for link in i.links]
    return None


def save_texture(image, path, limit, hair_tint=None, flat=None, gain=1.0):
    width, height = image.size
    pixels = np.empty(width * height * 4, dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape(-1, 4)
    if hair_tint:
        grey = np.clip(pixels[:, :3] @ np.array([.2126, .7152, .0722]) * gain / .75, 0, 1)[:, None]
        colour = np.array(hair_tint)
        linear = colour * .12 * (1 - grey) + np.minimum(1, colour * 2.6) * grey
        pixels[:, :3] = np.where(linear < .0031308, linear * 12.92, 1.055 * np.power(linear, 1 / 2.4) - .055)
    if flat:
        pixels[:, :3] = flat
    out = bpy.data.images.new("bake", width, height, alpha=True)
    out.pixels.foreach_set(pixels.ravel())
    if max(width, height) > limit:
        ratio = limit / max(width, height)
        out.scale(int(width * ratio), int(height * ratio))
    out.filepath_raw, out.file_format = path, "PNG"
    out.save()
    bpy.data.images.remove(out)


def main():
    key = sys.argv[sys.argv.index("--") + 1]
    folder = os.path.join(UNITY, key)
    os.makedirs(folder, exist_ok=True)
    bpy.ops.wm.read_homefile(use_empty=True)
    tint = cast.CAST[key].pop("hair_tint", None)
    body, rig = cast.build(key, skin_type="GAMEENGINE")
    parts = []
    for obj in [o for o in bpy.data.objects if o.type == "MESH"]:
        role = "body" if obj == body else obj.name.split(".", 1)[-1]
        bake_mesh(obj, {"covered", "HelperGeometry", "JointCubes"} if obj == body else {"covered"}, obj == body and cast.CAST[key].get("sleeved", False))
        obj.name = role
        entry = {"mesh": role, "albedo": "", "normal": "", "transparent": any(w in role for w in ("eyebrow", "eyelash", "bob", "updo", "hair", "short", "bun", "braid", "beard", "moustache"))}
        material = obj.material_slots[0].material if obj.material_slots else None
        if material:
            for socket, field in (("Base Color", "albedo"), ("Normal", "normal")):
                image = find_image(material, socket)
                if image and image.size[0]:
                    entry[field] = f"{role}_{field}"
                    is_hair = role == cast.CAST[key]["hair"] and field == "albedo"
                    save_texture(image, os.path.join(folder, entry[field] + ".png"), 2048, tint if is_hair else None,
                                 cast.CAST[key].get("brow_tint", (.27, .165, .11)) if role.startswith(("eyebrow", "mindfront_eyebrow")) else None, cast.CAST[key].get("hair_gain", 1.0))
        print("PART", role, len(obj.data.vertices), entry["albedo"], entry["normal"], len(obj.data.shape_keys.key_blocks) if obj.data.shape_keys else 0)
        parts.append(entry)
    with open(os.path.join(folder, "parts.json"), "w") as handle:
        json.dump({"parts": parts}, handle, indent=2)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, f"{key}.fbx"), use_selection=True, object_types={"ARMATURE", "MESH"},
                             add_leaf_bones=False, bake_anim=False, use_mesh_modifiers=False, mesh_smooth_type="FACE",
                             apply_scale_options="FBX_SCALE_ALL", path_mode="STRIP")
    print("EXPORT_OK", key, os.path.getsize(os.path.join(folder, f"{key}.fbx")))


main()
