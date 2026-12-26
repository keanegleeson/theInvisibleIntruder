"""Sea shells and carved skulls, grown from arithmetic.

A snail shell is one curve: a mouth that turns, drops and gets bigger by the same share each time round.
blender -b --python tools/blender/shells.py -- pictures   renders the six specimens for the workbench puzzle
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import kit
import numpy as np
from mathutils import Matrix, Vector

KINDS = {
    #         growth, turns, offset, drop, half width, half height, canal, spikes, flare
    "chank": (1.62, 5.5, .30, 1.10, .44, .60, 1.35, 0, .10),
    "conch": (1.85, 5.0, .34, .80, .48, .60, 1.05, 9, .75),
    "whelk": (1.55, 6.0, .34, 1.35, .40, .50, .80, 0, .12),
    "moon": (2.30, 4.0, .42, .34, .56, .52, .0, 0, .05),
    "auger": (1.22, 11.0, .30, 1.95, .30, .34, .25, 0, .05),
}
COATS = {
    "chank": ((.70, .53, .34), (.42, .18, .07), 0), "conch": ((.80, .56, .40), (.70, .26, .17), 2), "whelk": ((.58, .43, .28), (.25, .12, .06), 4), "moon": ((.58, .46, .35), (.24, .15, .13), 3),
    "auger": ((.80, .66, .46), (.50, .24, .10), 5), "scallop": ((.86, .50, .36), (.56, .16, .10), 0), "cowrie": ((.80, .66, .44), (.24, .10, .045), 0), "clam": ((.78, .74, .66), (.50, .46, .42), 0),
}


def diary(seed, count=70):
    """Growth lines at uneven distances, the way real seasons are."""
    rng = np.random.default_rng(seed)
    gaps = rng.gamma(2.2, 1.0, count)
    return np.cumsum(gaps) / gaps.sum(), rng.uniform(.25, 1, count)


def noise(shape, rng, cells):
    grid = rng.uniform(-1, 1, (cells[0] + 1, cells[1] + 1))
    ys, xs = np.linspace(0, cells[0] - 1e-6, shape[0]), np.linspace(0, cells[1] - 1e-6, shape[1])
    y, x = ys.astype(int), xs.astype(int)
    fy, fx = (ys - y)[:, None], (xs - x)[None]
    fy, fx = fy * fy * (3 - 2 * fy), fx * fx * (3 - 2 * fx)
    return (grid[np.ix_(y, x)] * (1 - fx) + grid[np.ix_(y, x + 1)] * fx) * (1 - fy) + (grid[np.ix_(y + 1, x)] * (1 - fx) + grid[np.ix_(y + 1, x + 1)] * fx) * fy


def coat(kind, seed, made=False, plaster=False):
    """The colour of a shell: u runs along its growth and v around its mouth."""
    base, mark, bands = COATS[kind]
    wide, high = 2048, 256
    rng = np.random.default_rng(seed + 1000)
    u, v = np.linspace(0, 1, wide)[None], np.linspace(0, 1, high)[:, None]
    colour = np.array(base)[None, None] * (1 + .10 * noise((high, wide), rng, (5, 40)))[..., None]
    amount = np.zeros((high, wide))
    if bands:
        amount += .55 * np.clip(np.cos(v * math.tau * bands + 1) - .55, 0, 1) * 2
    amount += .75 * np.clip(noise((high, wide), rng, (7, 60)) * 1.6 - .45, 0, 1)
    if kind == "cowrie":
        amount = np.zeros((high, wide))
        for _ in range(900):
            x, y, r = rng.uniform(0, wide), rng.uniform(.12, .88) * high, rng.uniform(3, 9)
            ix = np.arange(int(x - r * 3), int(x + r * 3)) % wide
            iy = np.arange(max(0, int(y - r)), min(high, int(y + r)))
            amount[np.ix_(iy, ix)] = np.maximum(amount[np.ix_(iy, ix)], ((((np.arange(len(ix)) - r * 3) / 2.6) ** 2)[None] + ((iy - y) ** 2)[:, None] < r * r) * rng.uniform(.5, 1))
    colour = colour * (1 - amount[..., None]) + np.array(mark)[None, None] * amount[..., None]
    if kind != "cowrie":
        places, depth = diary(seed)
        for at, deep in zip(places, depth):
            wobble = .0016 * np.sin(v * 9 + at * 40)
            colour *= (1 - .60 * deep * np.exp(-((u - at + wobble) / .0013) ** 2))[..., None]
    if plaster:
        colour = np.full((high, wide, 3), .82) * (1 + .05 * noise((high, wide), rng, (5, 40)))[..., None]
    colour = np.clip(colour, 0, 1)
    pixels = np.concatenate([np.power(colour, 1 / 2.2), np.ones((high, wide, 1))], -1).astype(np.float32)
    image = bpy.data.images.new(f"coat_{kind}_{seed}", wide, high)
    image.pixels.foreach_set(pixels.ravel())
    image.pack()
    name = f"Shell{kind}{seed}{made}{plaster}"
    material = kit.plain(name, (1, 1, 1), .16 if kind == "cowrie" else .72 if plaster else .34)
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    if not shader.inputs["Base Color"].is_linked:
        texture = nodes.new("ShaderNodeTexImage")
        texture.image = image
        links.new(texture.outputs[0], shader.inputs["Base Color"])
        if made:
            seam(material, shader, texture)
    return material


def seam(material, shader, texture):
    """A straight ridge where the two halves of a mold met."""
    nodes, links = material.node_tree.nodes, material.node_tree.links

    def math_node(kind, a, b=None):
        node = nodes.new("ShaderNodeMath")
        node.operation = kind
        links.new(a, node.inputs[0]) if not isinstance(a, float) else setattr(node.inputs[0], "default_value", a)
        if b is not None:
            links.new(b, node.inputs[1]) if not isinstance(b, float) else setattr(node.inputs[1], "default_value", b)
        return node.outputs[0]
    coords, split = nodes.new("ShaderNodeTexCoord"), nodes.new("ShaderNodeSeparateXYZ")
    links.new(coords.outputs["Object"], split.inputs[0])
    ridge = math_node("SUBTRACT", 1.0, math_node("MINIMUM", math_node("DIVIDE", math_node("ABSOLUTE", split.outputs[0]), .011), 1.0))
    bump = nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value, bump.inputs["Distance"].default_value = 1.0, .02
    links.new(ridge, bump.inputs["Height"])
    links.new(bump.outputs[0], shader.inputs["Normal"])
    mix = nodes.new("ShaderNodeMix")
    mix.data_type = "RGBA"
    links.new(math_node("MULTIPLY", ridge, .5), mix.inputs[0])
    links.new(texture.outputs[0], mix.inputs[6])
    mix.inputs[7].default_value = (.86, .84, .80, 1)
    links.new(mix.outputs[2], shader.inputs["Base Color"])


def mesh(name, verts, faces, uvs, material, thickness):
    data = bpy.data.meshes.new(name)
    data.from_pydata([tuple(p) for p in verts], [], faces)
    layer = data.uv_layers.new(name="UVMap")
    for loop in data.loops:
        layer.data[loop.index].uv = uvs[loop.vertex_index]
    data.materials.append(material)
    for polygon in data.polygons:
        polygon.use_smooth = True
    obj = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(obj)
    if thickness:
        obj.modifiers.new("Wall", "SOLIDIFY").thickness = thickness
    return obj


def spiral(kind, material, left=False, chip=False):
    """A snail shell one unit tall with its spire up and its middle at the origin."""
    growth, turns, offset, drop, wide, tall, canal, spikes, flare = KINDS[kind]
    along, around = int(turns * 64), 40
    verts, uvs = [], []
    for i in range(along + 1):
        turn = turns * i / along
        size = growth ** (turn - turns)
        late = max(0, 1 - (turns - turn) / .30)
        ridge = 1 + (.34 * max(0, math.cos(turn * math.tau * spikes / 2)) ** 5 if spikes else 0)
        for j in range(around):
            a = math.tau * j / around
            low = math.exp(-((math.degrees(math.atan2(math.sin(a + math.pi / 2), math.cos(a + math.pi / 2))) / 42) ** 2))
            shoulder = math.exp(-((a - .75) / .35) ** 2)
            r = offset + wide * math.cos(a) * (1 + flare * late * (math.cos(a) > 0)) * (1 + (ridge - 1) * shoulder)
            z = -drop + tall * math.sin(a) * (1 + canal * low)
            r -= canal * low * .16
            if chip and i == along and 6 <= j <= 9:
                r *= .93
            angle = turn * math.tau * (-1 if left else 1)
            verts.append((size * r * math.cos(angle), size * r * math.sin(angle), size * z))
            uvs.append((turn / turns, j / around))
    faces = []
    for i in range(along):
        for j in range(around):
            k = (j + 1) % around
            q = (i * around + j, i * around + k, (i + 1) * around + k, (i + 1) * around + j)
            faces.append(q[::-1] if left else q)
    points = np.array(verts)
    low, high = points.min(0), points.max(0)
    points = (points - (low + high) / 2) / (high[2] - low[2])
    return mesh(f"Shell_{kind}", points, faces, uvs, material, .012)


def fan(material, ribs=19, depth=.022, wavy=0.0):
    """One valve of a scallop, hinge down, lying in the XZ plane and bulging toward -Y."""
    rows, columns = 60, 180
    verts, uvs, faces = [], [], []
    for i in range(rows + 1):
        r = i / rows
        for j in range(columns + 1):
            a = math.radians(-64 + 128 * j / columns)
            reach = r * (.74 + .26 * math.cos(a * 1.35)) * (1 + .010 * math.cos(ribs * a * 2.8) * r)
            rib = depth * math.cos(ribs * a * 2.8) * min(1, r * 1.6)
            dome = .30 * math.sqrt(max(0, 1 - ((r - .42) / .60) ** 2)) if r > .42 else .30 * math.sin(r / .42 * math.pi / 2)
            verts.append((reach * math.sin(a), -dome * math.cos(a * 1.15) - rib - wavy * r ** 3 * math.cos(ribs * a * 2.8), reach * math.cos(a) - .5))
            uvs.append((.03 + .94 * r, j / columns))
    for i in range(rows):
        for j in range(columns):
            q = i * (columns + 1) + j
            faces.append((q, q + 1, q + columns + 2, q + columns + 1))
    for side in (-1, 1):
        start = len(verts)
        for i in range(7):
            for j in range(5):
                u, v = i / 6, j / 4
                verts.append((side * u * .24, -.035 - .03 * (1 - u) - .008 * math.cos(v * 12), -.50 + .015 + v * (.17 - .04 * u) + .03 * u * (v - .5)))
                uvs.append((.05 + v * .06, .5))
        for i in range(6):
            for j in range(4):
                q = start + i * 5 + j
                faces.append((q, q + 1, q + 6, q + 5))
    return mesh("Shell_scallop", verts, faces, uvs, material, .012)


def cowrie(material):
    """A glossy egg with a toothed slit underneath, lying along X with its back up."""
    rows, columns, verts, uvs, faces = 48, 96, [], [], []
    for i in range(rows + 1):
        t = math.pi * i / rows
        for j in range(columns):
            a = math.tau * j / columns
            x, r = -math.cos(t), math.sin(t) ** .82
            y, z = r * math.sin(a), r * math.cos(a)
            slit = math.exp(-(y / .10) ** 2) * (z < 0) * min(1, r * 1.5)
            teeth = .035 * math.cos(x * 60) * math.exp(-((abs(y) - .16) / .09) ** 2) * (z < 0)
            z = max(z * .62, -.34) + .13 * slit + teeth
            verts.append((x * .5 * (1 + .03 * math.cos(a)), y * .5 * .66 * (1 - .10 * x), z * .5))
            uvs.append((j / columns, i / rows))
    for i in range(rows):
        for j in range(columns):
            k = (j + 1) % columns
            faces.append((i * columns + j, i * columns + k, (i + 1) * columns + k, (i + 1) * columns + j))
    obj = mesh("Shell_cowrie", verts, faces, uvs, material, 0)
    layer = obj.data.uv_layers.active.data
    for polygon in obj.data.polygons:
        us = [layer[l].uv.x for l in polygon.loop_indices]
        if max(us) - min(us) > .5:
            for l in polygon.loop_indices:
                if layer[l].uv.x < .5:
                    layer[l].uv.x += 1
    return obj


_grown = {}


def shell(kind, location, size, turn=0.0, tip=0.0, lean=0.0, seed=1, left=False, made=False, plaster=False, chip=False):
    """Sets down a shell. size is its longest side in metres; tip lays a snail shell over on its side."""
    key = (kind, seed, left, made, plaster, chip)
    if key not in _grown or _grown[key].name not in bpy.data.meshes:
        coating = coat(kind, seed, made, plaster)
        obj = {"scallop": fan, "clam": lambda m: fan(m, 5, .075, .10), "cowrie": cowrie}.get(kind, lambda m: spiral(kind, m, left, chip))(coating)
        _grown[key] = obj.data
        walls = [m.thickness for m in obj.modifiers]
        bpy.data.objects.remove(obj)
        _grown[key]["wall"] = walls[0] if walls else 0
    obj = bpy.data.objects.new(f"Shell_{kind}", _grown[key])
    if _grown[key]["wall"]:
        obj.modifiers.new("Wall", "SOLIDIFY").thickness = _grown[key]["wall"]
    bpy.context.collection.objects.link(obj)
    obj.matrix_world = Matrix.Translation(location) @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Rotation(math.radians(tip), 4, "Y") @ Matrix.Rotation(math.radians(lean), 4, "X") @ Matrix.Scale(size, 4)
    return obj


# ---------------------------------------------------------------------- SKULLS

_skull = {}


def ellipsoid(at, size):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=20, radius=1, location=at)
    obj = bpy.context.active_object
    obj.scale = size
    return obj


def skull_mesh(material):
    """A simplified skull 0.2 m tall, carved rather than anatomical. It faces -Y and its base is at the origin."""
    if "mesh" in _skull and _skull["mesh"].name in bpy.data.meshes:
        return _skull["mesh"]
    solid = [ellipsoid((0, .022, .136), (.069, .086, .068)), ellipsoid((0, -.036, .118), (.058, .044, .048)), ellipsoid((0, -.050, .070), (.040, .036, .040)), ellipsoid((0, -.052, .030), (.031, .036, .026)),
             ellipsoid((0, -.030, .094), (.056, .040, .030)), ellipsoid((.043, -.046, .080), (.021, .024, .014)), ellipsoid((-.043, -.046, .080), (.021, .024, .014)), ellipsoid((.027, -.070, .1175), (.030, .014, .008)), ellipsoid((-.027, -.070, .1175), (.030, .014, .008)),
             ellipsoid((.042, -.012, .052), (.013, .026, .036)), ellipsoid((-.042, -.012, .052), (.013, .026, .036)), ellipsoid((.028, -.038, .026), (.017, .034, .017)), ellipsoid((-.028, -.038, .026), (.017, .034, .017)), ellipsoid((0, .03, .070), (.046, .05, .04))]
    bpy.ops.object.select_all(action="DESELECT")
    for obj in solid:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = solid[0]
    bpy.ops.object.join()
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    skull = bpy.context.active_object
    remesh = skull.modifiers.new("Remesh", "REMESH")
    remesh.mode, remesh.voxel_size = "VOXEL", .0028
    smooth = skull.modifiers.new("Smooth", "SMOOTH")
    smooth.factor, smooth.iterations = .5, 26
    holes = [ellipsoid((.0265, -.080, .0985), (.0200, .034, .0185)), ellipsoid((-.0265, -.080, .0985), (.0200, .034, .0185)), ellipsoid((.0048, -.086, .0725), (.0068, .024, .0125)), ellipsoid((-.0048, -.086, .0725), (.0068, .024, .0125)),
             ellipsoid((.070, -.026, .096), (.011, .022, .020)), ellipsoid((-.070, -.026, .096), (.011, .022, .020)), ellipsoid((0, -.090, .0455), (.030, .030, .0022))]
    for i, hole in enumerate(holes):
        cut = skull.modifiers.new(f"Cut{i}", "BOOLEAN")
        cut.operation, cut.object, cut.solver = "DIFFERENCE", hole, "EXACT"
    for i in range(9):
        for z in (.0395, .0525):
            x = (i - 4) * .0066
            groove = ellipsoid((x + .0033, -.0855 + abs(x) * .45, z), (.0008, .009, .0066))
            holes.append(groove)
            cut = skull.modifiers.new("Tooth", "BOOLEAN")
            cut.operation, cut.object, cut.solver = "DIFFERENCE", groove, "EXACT"
    graph = bpy.context.evaluated_depsgraph_get()
    data = bpy.data.meshes.new_from_object(skull.evaluated_get(graph))
    for obj in holes + [skull]:
        bpy.data.objects.remove(obj)
    data.materials.clear()
    data.materials.append(material)
    for polygon in data.polygons:
        polygon.use_smooth = True
        polygon.material_index = 0
    _skull["mesh"] = data
    return data


def bone(name="CarvedBone", colour=(.70, .61, .46)):
    """Limewood or plaster rubbed with wax: pale on the high places and dark in the hollows."""
    material = kit.plain(name, colour, .5)
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(n for n in nodes if n.type == "BSDF_PRINCIPLED")
    if not shader.inputs["Base Color"].is_linked:
        shade = nodes.new("ShaderNodeAmbientOcclusion")
        shade.inputs["Distance"].default_value = .035
        ramp = nodes.new("ShaderNodeValToRGB")
        ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[0].position = (*[c * .16 for c in colour], 1), .15
        ramp.color_ramp.elements[1].color, ramp.color_ramp.elements[1].position = (*colour, 1), .85
        links.new(shade.outputs[1], ramp.inputs[0])
        links.new(ramp.outputs[0], shader.inputs["Base Color"])
        grain, bump = nodes.new("ShaderNodeTexNoise"), nodes.new("ShaderNodeBump")
        grain.inputs["Scale"].default_value, bump.inputs["Strength"].default_value, bump.inputs["Distance"].default_value = 90, .18, .002
        links.new(grain.outputs[0], bump.inputs["Height"])
        links.new(bump.outputs[0], shader.inputs["Normal"])
    return material


def skull(location, turn=0.0, size=1.0, tilt=0.0):
    obj = bpy.data.objects.new("Skull", skull_mesh(bone()))
    bpy.context.collection.objects.link(obj)
    obj.matrix_world = Matrix.Translation(location) @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Rotation(math.radians(tilt), 4, "X") @ Matrix.Scale(size, 4)
    return obj


# ---------------------------------------------------------------------- THE SIX SPECIMENS

SPECIMENS = [
    ("specimen_0", dict(kind="chank", seed=11, left=True, chip=True, tip=62, turn=8)),
    ("specimen_1", dict(kind="chank", seed=11, left=True, chip=True, tip=62, turn=8)),
    ("specimen_2", dict(kind="conch", seed=23, tip=58, turn=-12)),
    ("specimen_3", dict(kind="scallop", seed=31, made=True)),
    ("specimen_4", dict(kind="whelk", seed=47, made=True, tip=60, turn=0)),
    ("specimen_5", dict(kind="cowrie", seed=59, turn=-16)),
]


def crack(points, material):
    curve = bpy.data.curves.new("Crack", "CURVE")
    curve.dimensions, curve.bevel_depth = "3D", .005
    spline = curve.splines.new("POLY")
    spline.points.add(len(points) - 1)
    for point, co in zip(spline.points, points):
        point.co = (*co, 1)
    curve.materials.append(material)
    obj = bpy.data.objects.new("Crack", curve)
    bpy.context.collection.objects.link(obj)
    return obj


def pictures(small=False):
    rooms = os.path.join(kit.ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Rooms")
    for index, (name, spec) in enumerate(SPECIMENS):
        kit.reset()
        _grown.clear()
        spec = dict(spec)
        obj = shell(location=(0, 0, 0), size=1.0, **spec)
        bpy.context.view_layer.update()
        low = min((obj.matrix_world @ v.co).z for v in obj.data.vertices)
        cloth = kit.haven_material("hessian_230", (.20, .26, .28) if index != 1 else (.20, .26, .28), .8)
        kit.box("Cloth", (-4, -4, low - .05), (4, 5, low), cloth, .9, "x", 0)
        if spec["kind"] == "conch":
            from mathutils.bvhtree import BVHTree
            tree = BVHTree.FromPolygons([obj.matrix_world @ v.co for v in obj.data.vertices], [p.vertices[:] for p in obj.data.polygons])
            rng, trail, x = np.random.default_rng(4), [], .0
            for k in range(26):
                x += rng.uniform(-.034, .034)
                hit = tree.ray_cast(Vector((-.16 + k * .012 + x * .4, -.05 + x, 3)), Vector((0, 0, -1)))[0]
                if hit:
                    trail.append(tuple(hit + Vector((0, 0, .016))))
            crack(trail, kit.plain("CrackInk", (.06, .035, .02), .9))
        kit.light("Key", "AREA", (-2.2, .3, 1.3), 125, (1, .84, .62), .35, target=(0, 0, 0))
        kit.light("Fill", "AREA", (2.0, -1.5, 2.4), 40, (.70, .80, 1.0), 1.4, target=(0, 0, 0))
        kit.sky("lake_pier", .05)
        kit.cycles(24 if small else 96)
        eye = (0, -1.25, 1.75) if spec["kind"] != "scallop" else (0, -2.1, .55)
        kit.camera(eye, (0, 0, -.03 if spec["kind"] != "scallop" else -.05), 66 if spec["kind"] != "scallop" else 58)
        kit.render(os.path.join(kit.WORK, "previews" if small else "final", f"{name}.png") if small else os.path.join(rooms, f"{name}.png"), 256 if small else 640, 256 if small else 640)


if __name__ == "__main__" and "--" in sys.argv:
    mode = sys.argv[sys.argv.index("--") + 1]
    if mode in ("pictures", "small"):
        pictures(mode == "small")
    elif mode == "skull":
        kit.reset()
        skull((0, 0, 0), 25)
        skull((.22, .05, 0), -20)
        kit.box("Shelf", (-1, -1, -.05), (1, 1, 0), kit.haven_material("wood_table_001", (.5, .3, .2), 1), 1.2, "x", 0)
        kit.light("Key", "AREA", (-.6, -.7, .7), 9, (1, .8, .55), .2, target=(0, 0, .1))
        kit.sky("lake_pier", .1)
        kit.cycles(32)
        kit.camera((.08, -.62, .19), (.09, 0, .095), 45)
        kit.render(os.path.join(kit.WORK, "previews", "skull.png"), 640, 400)
    print("SHELLS_OK")
