"""Shared set-building helpers for the pre-rendered rooms. Units are metres."""
import math
import os

import bpy
from mathutils import Matrix, Vector

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
WORK = os.path.join(ROOT, "tools", "_work")
HAVEN = os.path.join(WORK, "polyhaven")
_materials = {}


def reset():
    bpy.ops.wm.read_homefile(use_empty=True)
    _materials.clear()


def haven_material(name, tint=None, darken=1.0):
    """Appends a Poly Haven surface, optionally multiplied by a stain colour."""
    key = (name, tint, darken)
    if key in _materials:
        return _materials[key]
    path = os.path.join(HAVEN, "textures", name, f"{name}.blend")
    with bpy.data.libraries.load(path) as (src, dst):
        dst.materials = [m for m in src.materials if name in m] or src.materials[:1]
    material = dst.materials[0]
    colour = tuple(c * darken for c in (tint or (1, 1, 1)))
    if colour != (1, 1, 1):
        nodes, links = material.node_tree.nodes, material.node_tree.links
        shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
        source = shader.inputs["Base Color"].links[0].from_socket
        mix = nodes.new("ShaderNodeMix")
        mix.data_type, mix.blend_type = "RGBA", "MULTIPLY"
        mix.inputs[0].default_value = 1
        links.new(source, mix.inputs[6])
        mix.inputs[7].default_value = (*colour, 1)
        links.new(mix.outputs[2], shader.inputs["Base Color"])
    _materials[key] = material
    return material


def plain(name, colour, roughness=0.5, metallic=0.0, emission=0.0, transmission=0.0):
    if name in _materials:
        return _materials[name]
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = (*colour, 1)
    shader.inputs["Roughness"].default_value = roughness
    shader.inputs["Metallic"].default_value = metallic
    shader.inputs["Transmission Weight"].default_value = transmission
    if emission:
        shader.inputs["Emission Color"].default_value = (*colour, 1)
        shader.inputs["Emission Strength"].default_value = emission
    _materials[name] = material
    return material


def box(name, low, high, material, tile=2.0, grain="auto", bevel=0.004):
    """Axis-aligned box with metre-scaled UVs. grain is the axis the wood runs along."""
    low, high = Vector(low), Vector(high)
    size = high - low
    run = max(range(3), key=lambda i: size[i]) if grain == "auto" else "xyz".index(grain)
    verts = [(x, y, z) for x in (low.x, high.x) for y in (low.y, high.y) for z in (low.z, high.z)]
    faces = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    uv = mesh.uv_layers.new(name="UVMap")
    for polygon in mesh.polygons:
        normal = max(range(3), key=lambda i: abs(polygon.normal[i]))
        axes = [i for i in range(3) if i != normal]
        along = run if run in axes else axes[0]
        across = next(i for i in axes if i != along)
        for loop in polygon.loop_indices:
            co = mesh.vertices[mesh.loops[loop].vertex_index].co
            uv.data[loop].uv = (co[across] / tile, co[along] / tile)
    mesh.materials.append(material)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    if bevel:
        modifier = obj.modifiers.new("Bevel", "BEVEL")
        modifier.width, modifier.segments = bevel, 2
    return obj


def cylinder(name, centre, radius, depth, material, axis="z", segments=32):
    bpy.ops.mesh.primitive_cylinder_add(radius=radius, depth=depth, vertices=segments, location=centre)
    obj = bpy.context.active_object
    obj.name = name
    if axis == "x":
        obj.rotation_euler.y = math.pi / 2
    elif axis == "y":
        obj.rotation_euler.x = math.pi / 2
    obj.data.materials.append(material)
    for polygon in obj.data.polygons:
        polygon.use_smooth = len(polygon.vertices) == 4
    return obj


def wall(name, axis, position, span, height, thickness, material, openings=(), tile=2.0, grain="z"):
    """Wall in the plane axis=position. openings are (start, end, sill, head)."""
    def piece(index, a, b, z0, z1):
        if b - a < 0.001 or z1 - z0 < 0.001:
            return
        near, far = position - thickness / 2, position + thickness / 2
        low = (near, a, z0) if axis == "x" else (a, near, z0)
        high = (far, b, z1) if axis == "x" else (b, far, z1)
        box(f"{name}_{index}", low, high, material, tile, grain, bevel=0)

    cursor = span[0]
    for index, (a, b, sill, head) in enumerate(sorted(openings)):
        piece(f"{index}a", cursor, a, 0, height)
        piece(f"{index}b", a, b, 0, sill)
        piece(f"{index}c", a, b, head, height)
        cursor = b
    piece("end", cursor, span[1], 0, height)


def window(name, axis, position, a, b, sill, head, material, columns=3, rows=2):
    def bar(index, u0, u1, z0, z1, depth=0.05):
        low = (position - depth, u0, z0) if axis == "x" else (u0, position - depth, z0)
        high = (position + depth, u1, z1) if axis == "x" else (u1, position + depth, z1)
        box(f"{name}_{index}", low, high, material, 1.2)

    frame, muntin = 0.07, 0.028
    bar("left", a, a + frame, sill, head, 0.1)
    bar("right", b - frame, b, sill, head, 0.1)
    bar("top", a, b, head - frame, head, 0.1)
    bar("sill", a - 0.06, b + 0.06, sill - 0.02, sill + 0.045, 0.17)
    for i in range(1, columns):
        u = a + (b - a) * i / columns
        bar(f"v{i}", u - muntin / 2, u + muntin / 2, sill, head, 0.02)
    for i in range(1, rows):
        z = sill + (head - sill) * i / rows
        bar(f"h{i}", a, b, z - muntin / 2, z + muntin / 2, 0.02)


def place(name, location, turn=0.0, scale=1.0, keep=None, drop=()):
    """Appends a Poly Haven model. keep/drop filter its parts by substring."""
    path = os.path.join(HAVEN, "models", name, f"{name}.blend")
    with bpy.data.libraries.load(path) as (src, dst):
        dst.objects = src.objects
    transform = Matrix.Translation(location) @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Scale(scale, 4)
    added = []
    for obj in dst.objects:
        if obj is None:
            continue
        bpy.context.collection.objects.link(obj)
        added.append(obj)
    bpy.context.view_layer.update()
    for obj in added:
        if obj.parent is None:
            obj.matrix_world = transform @ obj.matrix_world
    for obj in added:
        rejected = (obj.type != "MESH" or obj.name.startswith("wdg_") or "LOD" in obj.name or "Sphere_" in obj.name
                    or (keep and not any(k in obj.name for k in keep)) or any(d in obj.name for d in drop))
        obj.hide_render = rejected
    return added


def light(name, kind, location, power, colour, size=0.1, target=None):
    data = bpy.data.lights.new(name, kind)
    data.energy, data.color = power, colour
    if kind == "AREA":
        data.size = size
    else:
        data.shadow_soft_size = size
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    obj.location = location
    if target is not None:
        obj.rotation_euler = (Vector(target) - Vector(location)).to_track_quat("-Z", "Y").to_euler()
    return obj


def sky(name, strength, turn=0.0, tint=(1, 1, 1)):
    world = bpy.data.worlds.new("Sky")
    bpy.context.scene.world = world
    world.use_nodes = True
    nodes, links = world.node_tree.nodes, world.node_tree.links
    background = nodes["Background"]
    image = nodes.new("ShaderNodeTexEnvironment")
    image.image = bpy.data.images.load(os.path.join(HAVEN, "skies", f"{name}.hdr"))
    coords, mapping = nodes.new("ShaderNodeTexCoord"), nodes.new("ShaderNodeMapping")
    mapping.inputs["Rotation"].default_value[2] = math.radians(turn)
    mix = nodes.new("ShaderNodeMix")
    mix.data_type, mix.blend_type = "RGBA", "MULTIPLY"
    mix.inputs[0].default_value = 1
    mix.inputs[7].default_value = (*tint, 1)
    links.new(coords.outputs["Generated"], mapping.inputs[0])
    links.new(mapping.outputs[0], image.inputs[0])
    links.new(image.outputs[0], mix.inputs[6])
    links.new(mix.outputs[2], background.inputs[0])
    background.inputs[1].default_value = strength


def night(strength=1.0):
    """A clear mountain night: deep blue overhead, paler at the skyline, with stars and thin moonlit cloud."""
    world = bpy.data.worlds.new("Night")
    bpy.context.scene.world = world
    world.use_nodes = True
    nodes, links = world.node_tree.nodes, world.node_tree.links

    def node(kind, **inputs):
        made = nodes.new(kind)
        for key, value in inputs.items():
            made.inputs[key].default_value = value
        return made

    coords, split = node("ShaderNodeTexCoord"), node("ShaderNodeSeparateXYZ")
    links.new(coords.outputs["Generated"], split.inputs[0])
    ramp = node("ShaderNodeValToRGB")
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = (.052, .078, .135, 1), .0
    ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = (.009, .016, .042, 1), .75
    links.new(split.outputs["Z"], ramp.inputs[0])
    stretch = node("ShaderNodeMapping", Scale=(1.0, 1.6, 5.0))
    links.new(coords.outputs["Generated"], stretch.inputs[0])
    cloud = node("ShaderNodeTexNoise", Scale=2.2, Detail=7.0, Roughness=.6)
    links.new(stretch.outputs[0], cloud.inputs["Vector"])
    veil = node("ShaderNodeValToRGB")
    veil.color_ramp.elements[0].color, veil.color_ramp.elements[0].position = (0, 0, 0, 1), .50
    veil.color_ramp.elements[1].color, veil.color_ramp.elements[1].position = (.050, .066, .100, 1), .78
    links.new(cloud.outputs[0], veil.inputs[0])
    cells = node("ShaderNodeTexVoronoi", Scale=95.0)
    links.new(coords.outputs["Generated"], cells.inputs["Vector"])
    spark = node("ShaderNodeValToRGB")
    spark.color_ramp.elements[0].color, spark.color_ramp.elements[0].position = (1, 1, 1, 1), .0
    spark.color_ramp.elements[1].color, spark.color_ramp.elements[1].position = (0, 0, 0, 1), .075
    links.new(cells.outputs["Distance"], spark.inputs[0])
    grey = node("ShaderNodeRGBToBW")
    links.new(cells.outputs["Color"], grey.inputs[0])
    power = node("ShaderNodeMath")
    power.operation, power.inputs[1].default_value = "POWER", 5.0
    links.new(grey.outputs[0], power.inputs[0])
    stars = node("ShaderNodeMix")
    stars.data_type, stars.blend_type = "RGBA", "MULTIPLY"
    stars.inputs[0].default_value = 1
    links.new(spark.outputs[0], stars.inputs[6])
    links.new(power.outputs[0], stars.inputs[7])
    total = ramp.outputs[0]
    for part, amount in ((veil.outputs[0], 1.0), (stars.outputs[2], 9.0)):
        add = node("ShaderNodeVectorMath")
        add.operation, add.inputs[2].default_value = "MULTIPLY_ADD", (0, 0, 0)
        add.inputs[1].default_value = (amount,) * 3
        links.new(part, add.inputs[0])
        links.new(total, add.inputs[2])
        total = add.outputs[0]
    links.new(total, nodes["Background"].inputs[0])
    nodes["Background"].inputs[1].default_value = strength


def text(body, location, size, material, facing="south", extrude=0.001):
    curve = bpy.data.curves.new(f"Text_{body[:12]}", "FONT")
    curve.body, curve.size, curve.extrude = body, size, extrude
    curve.align_x = curve.align_y = "CENTER"
    curve.materials.append(material)
    obj = bpy.data.objects.new(curve.name, curve)
    bpy.context.collection.objects.link(obj)
    turn = {"south": 0, "east": 90, "north": 180, "west": -90}[facing]
    obj.rotation_euler = (math.pi / 2, 0, math.radians(turn))
    obj.location = location
    return obj


def cycles(samples, exposure=0.0):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    prefs = bpy.context.preferences.addons["cycles"].preferences
    for backend in ("CUDA",):  # OptiX lists the GPU but fails on driver 526.47
        prefs.compute_device_type = backend
        prefs.get_devices()
        for device in prefs.devices:
            device.use = device.type == backend
        if any(device.use for device in prefs.devices):
            break
    print("DEVICE", backend, [device.name for device in prefs.devices if device.use] or "CPU ONLY - this will be slow")
    scene.cycles.device = "CPU" if os.environ.get("TI_CPU") else "GPU"
    scene.cycles.samples = samples
    scene.cycles.use_denoising = True
    scene.cycles.max_bounces = 10
    scene.cycles.sample_clamp_indirect = 6
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"
    scene.view_settings.exposure = exposure


def camera(location, target=None, lens=20, panorama=False):
    scene = bpy.context.scene
    data = bpy.data.cameras.new("Camera")
    obj = bpy.data.objects.new("Camera", data)
    bpy.context.collection.objects.link(obj)
    obj.location = location
    data.clip_start = 0.02
    if panorama:
        data.type = "PANO"
        data.panorama_type = "EQUIRECTANGULAR"
        obj.rotation_euler = (math.pi / 2, 0, 0)
    else:
        data.lens = lens
        obj.rotation_euler = (Vector(target) - Vector(location)).to_track_quat("-Z", "Y").to_euler()
    scene.camera = obj
    return obj


def render(path, width, height):
    scene = bpy.context.scene
    scene.render.resolution_x, scene.render.resolution_y = width, height
    scene.render.resolution_percentage = 100
    scene.render.filepath = path
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.render.render(write_still=True)
    print("RENDERED", path)
