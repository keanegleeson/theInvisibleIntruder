"""Cuts clothes the asset packs don't have: a zip jacket with ribbed cuffs and waistband, and a rolled turtleneck."""
import math

import bmesh
import bpy
import numpy as np
from mathutils import Vector
from mathutils.kdtree import KDTree


def shaped(obj):
    """Vertex positions with modelling shape keys applied, in world space."""
    points = [v.co.copy() for v in obj.data.vertices]
    if obj.data.shape_keys:
        blocks = obj.data.shape_keys.key_blocks
        points = [p.co.copy() for p in blocks[0].data]
        for block in blocks[1:]:
            if block.value:
                for i, p in enumerate(block.data):
                    points[i] += (p.co - blocks[0].data[i].co) * block.value
    return [obj.matrix_world @ p for p in points]


def positions(mesh, size):
    """The place on the garment that each pixel of its texture lands on."""
    points = np.array([v.co[:] for v in mesh.vertices])
    place, known = np.zeros((size, size, 3)), np.zeros((size, size), bool)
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
    return place, known


def cloth(name, pixels):
    size = pixels.shape[0]
    image = bpy.data.images.new(name, size, size)
    image.pixels.foreach_set(np.concatenate([np.clip(pixels, 0, 1), np.ones((size, size, 1))], -1).astype(np.float32).ravel())
    image.pack()
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    shader = next(n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    node = material.node_tree.nodes.new("ShaderNodeTexImage")
    node.image = image
    material.node_tree.links.new(node.outputs[0], shader.inputs["Base Color"])
    shader.inputs["Roughness"].default_value = .8
    return material


def trousers_only(obj, colour):
    """Drops the shirt from a one-piece suit of clothes and presses the denim fade out of what is left."""
    edit = bmesh.new()
    edit.from_mesh(obj.data)
    reached, queue = set(), [max(edit.verts, key=lambda v: v.co.z)]
    while queue:
        v = queue.pop()
        if v not in reached:
            reached.add(v)
            queue += [e.other_vert(v) for e in v.link_edges]
    bmesh.ops.delete(edit, geom=list(reached), context="VERTS")
    edit.to_mesh(obj.data)
    edit.free()
    for slot in obj.material_slots:
        for node in slot.material.node_tree.nodes:
            if node.type == "TEX_IMAGE" and node.outputs[0].is_linked and node.outputs[0].links[0].to_node.type != "NORMAL_MAP":
                width, height = node.image.size
                pixels = np.empty(width * height * 4, np.float32)
                node.image.pixels.foreach_get(pixels)
                grey = pixels.reshape(-1, 4)[:, :3].mean(1)
                shade = np.clip(1 + (grey - np.median(grey)) * .35, .8, 1.2)
                rgba = np.ones((width * height, 4), np.float32)
                rgba[:, :3] = np.power(np.array(colour), 1 / 2.2) * shade[:, None]
                image = bpy.data.images.new("trousers", width, height)
                image.pixels.foreach_set(rgba.ravel())
                image.pack()
                node.image = image


def tuck(trousers, top):
    """Pulls the waist of the trousers in so it stays under the hem of an untucked top."""
    hem = min(p.z for p in shaped(top))
    matrix = trousers.matrix_world
    points = [matrix @ v.co for v in trousers.data.vertices]
    waist = [p for p in points if p.z > hem - .03]
    middle = sum(waist, Vector()) / len(waist)
    turn = matrix.inverted()
    for v, p in zip(trousers.data.vertices, points):
        pull = max(0, min(1, (p.z - hem + .012) / .03))
        if pull:
            out = Vector((p.x - middle.x, p.y - middle.y, 0))
            v.co = turn @ (p - out.normalized() * min(.028, out.length) * pull)


def skirt_only(dress, top):
    """Cuts a dress down to a skirt that starts just inside the hem of the sweater worn over it."""
    hem = min(p.z for p in shaped(top))
    points = shaped(dress)
    if dress.data.shape_keys:
        dress.shape_key_clear()
    turn = dress.matrix_world.inverted()
    for v, p in zip(dress.data.vertices, points):
        v.co = turn @ p
    tuck(dress, top)
    edit = bmesh.new()
    edit.from_mesh(dress.data)
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if (dress.matrix_world @ v.co).z > hem + .09], context="VERTS")
    edit.to_mesh(dress.data)
    edit.free()


def tweed(obj, colour):
    """Reweaves the dark wool of a suit in a new colour. The shirt and the striped tie keep theirs."""
    noise = np.random.default_rng(69)
    for slot in obj.material_slots:
        for node in slot.material.node_tree.nodes:
            if node.type == "TEX_IMAGE" and node.outputs[0].is_linked and node.outputs[0].links[0].to_node.type != "NORMAL_MAP":
                width, height = node.image.size
                pixels = np.empty(width * height * 4, np.float32)
                node.image.pixels.foreach_get(pixels)
                pixels = pixels.reshape(-1, 4)
                rgb = pixels[:, :3]
                grey, spread = rgb.mean(1), rgb.max(1) - rgb.min(1)
                wool = (grey < .42) & (spread < .05)
                shade = np.clip(grey / max(.02, np.median(grey[wool])), .5, 1.6) * noise.normal(1, .09, len(grey))
                pixels[wool, :3] = np.clip(np.power(np.array(colour), 1 / 2.2) * shade[wool, None], 0, 1)
                image = bpy.data.images.new("tweed", width, height)
                image.pixels.foreach_set(pixels.ravel())
                image.pack()
                node.image = image


def cotton(colour, size=512):
    """Plain cotton with a faint weave."""
    x = np.arange(size)
    weave = 1 + .025 * np.sin(x * 1.9)[None, :] * np.sin(x * 1.9)[:, None]
    return cloth("cotton", np.power(np.array(colour), 1 / 2.2)[None, None] * weave[..., None])


def ease(obj, amount):
    """Lets a garment out, so that whatever is worn under it stays under it."""
    points = shaped(obj)
    if obj.data.shape_keys:
        obj.shape_key_clear()
    turn = obj.matrix_world.inverted()
    for v, p in zip(obj.data.vertices, points):
        v.co = turn @ p
    obj.data.update()
    normals = [(obj.matrix_world.to_3x3() @ v.normal).normalized() for v in obj.data.vertices]
    for v, p, n in zip(obj.data.vertices, points, normals):
        v.co = turn @ (p + n * amount)


def leather(colour):
    material = cloth("leather", np.ones((64, 64, 3)) * np.power(np.array(colour), 1 / 2.2))
    next(n for n in material.node_tree.nodes if n.type == "BSDF_PRINCIPLED").inputs["Roughness"].default_value = .4
    return material


class Neck:
    """The neck as a stack of outlines, so collars can follow it."""

    def __init__(self, body, rig):
        self.points = shaped(body)
        skin = body.vertex_groups["body"].index if "body" in body.vertex_groups else None
        self.own = [i for i, v in enumerate(body.data.vertices) if skin is None or any(g.group == skin for g in v.groups)]
        self.base = rig.matrix_world @ rig.data.bones["neck_01"].head_local
        self.top = rig.matrix_world @ rig.data.bones["head"].head_local
        self.tree = KDTree(len(self.own))
        for i in self.own:
            self.tree.insert(self.points[i], i)
        self.tree.balance()
        self.body = body

    def ring(self, up, gap, count=48, flare=0.0):
        """An outline around the neck. up runs from 0 at its base to 1 at the skull."""
        centre = self.base.lerp(self.top, up)
        axis = (self.top - self.base).normalized()
        side = Vector((1, 0, 0))
        front = side.cross(axis).normalized()
        if front.y > 0:
            front = -front
        near = [self.points[i] - centre for i in self.own if (self.points[i] - centre).length < .12 and abs((self.points[i] - centre).dot(axis)) < .012]
        out = []
        for k in range(count):
            a = math.tau * k / count
            ray = side * math.sin(a) + front * math.cos(a)
            reach = [p.dot(ray) for p in near if (p - axis * p.dot(axis)).normalized().dot(ray) > .94]
            out.append(max(reach) if reach else .06)
        smooth = [sum(out[(k + j) % count] for j in range(-3, 4)) / 7 for k in range(count)]
        return [centre + (side * math.sin(math.tau * k / count) + front * math.cos(math.tau * k / count)) * (smooth[k] + gap) - axis * flare for k in range(count)]

    def weigh(self, obj, points):
        """Gives new cloth the bone weights of the skin nearest to it."""
        names = {g.index: g.name for g in self.body.vertex_groups}
        bones = {b for b in ("neck_01", "spine_03", "spine_02", "clavicle_l", "clavicle_r", "head")}
        for index, point in enumerate(points):
            weights = {}
            for _, i, _ in self.tree.find_n(point, 4):
                for g in self.body.data.vertices[i].groups:
                    if names[g.group] in bones:
                        weights[names[g.group]] = weights.get(names[g.group], 0) + g.weight
            total = sum(weights.values()) or 1
            for name, weight in (weights or {"neck_01": 1}).items():
                (obj.vertex_groups.get(name) or obj.vertex_groups.new(name=name)).add([index], weight / total, "REPLACE")


def rings_to_mesh(name, rings, material, rig, neck, closed=True):
    count = len(rings[0])
    verts = [p for ring in rings for p in ring]
    span = count if closed else count - 1
    faces = [(r * count + k, r * count + (k + 1) % count, (r + 1) * count + (k + 1) % count, (r + 1) * count + k) for r in range(len(rings) - 1) for k in range(span)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    layer = mesh.uv_layers.new(name="UVMap")
    for loop in mesh.loops:
        r, k = divmod(loop.vertex_index, count)
        layer.data[loop.index].uv = (.02 + .96 * k / count, .02 + .96 * r / (len(rings) - 1))
    mesh.materials.append(material)
    obj = bpy.data.objects.new(f"Human.{name}", mesh)
    bpy.context.collection.objects.link(obj)
    neck.weigh(obj, verts)
    obj.parent = rig
    obj.modifiers.new("Armature", "ARMATURE").object = rig
    return obj


def ribbed(name, colour, ribs, size=512):
    across = np.arange(size) / size
    shade = .80 + .28 * np.abs(np.sin(across * math.pi * ribs)) ** .7
    down = .92 + .10 * np.sin(np.arange(size) / size * math.pi)
    return cloth(name, np.power(np.array(colour), 1 / 2.2)[None, None] * shade[None, :, None] * down[:, None, None])


def turtleneck(body, rig, colour):
    """A rolled neck: up from inside the sweater, over, and halfway back down."""
    neck = Neck(body, rig)
    rings = [neck.ring(-.45, .012), neck.ring(-.20, .012), neck.ring(.02, .010), neck.ring(.22, .007), neck.ring(.46, .006), neck.ring(.62, .007), neck.ring(.68, .0105), neck.ring(.64, .0145), neck.ring(.46, .0165), neck.ring(.24, .018), neck.ring(.08, .0195), neck.ring(.05, .015)]
    return rings_to_mesh("rollneck", rings, ribbed("rollneck", colour, 64), rig, neck)


def collar_and_bow(body, rig, dress, colour, ribbon):
    """A small turned-down collar with a ribbon bow at the throat, and buttons down the front of the dress."""
    from mathutils.bvhtree import BVHTree
    neck, count = Neck(body, rig), 48
    rings = []
    for up, gap, drop in ((-.10, .014, 0), (.15, .010, 0), (.32, .010, 0), (.36, .014, 0), (.28, .020, 0), (.12, .028, .004), (-.04, .037, .010), (-.05, .033, .010)):
        ring = neck.ring(up, gap, count)
        kept = [ring[k % count] for k in range(2, count - 1)]
        rings.append([p + Vector((0, 0, -drop * (abs(k - len(kept) / 2) / (len(kept) / 2)) ** 3)) for k, p in enumerate(kept)])
    plain = np.ones((128, 128, 3)) * np.power(np.array(colour), 1 / 2.2)
    collar = rings_to_mesh("collar", rings, cloth("collar", plain), rig, neck, closed=False)
    throat = neck.ring(-.02, .034, count)[0]
    verts, faces = [], []

    def blob(centre, size, tilt=0.0):
        start = len(verts)
        for i in range(9):
            a = math.pi * i / 8
            for j in range(14):
                b = math.tau * j / 14
                x, z = size[0] * math.cos(a), size[2] * math.sin(a) * math.cos(b)
                y = size[1] * math.sin(a) * math.sin(b)
                verts.append(centre + Vector((x * math.cos(tilt) - z * math.sin(tilt), y, x * math.sin(tilt) + z * math.cos(tilt))))
        for i in range(8):
            for j in range(14):
                k = (j + 1) % 14
                faces.append((start + i * 14 + j, start + i * 14 + k, start + i * 14 + 14 + k, start + i * 14 + 14 + j))

    for side in (-1, 1):
        blob(throat + Vector((side * .017, -.002, .001)), (.016, .006, .0095), side * .25)
        blob(throat + Vector((side * .009, -.001, -.014)), (.013, .003, .005), side * -1.05)
    blob(throat + Vector((0, -.005, 0)), (.0055, .006, .006))
    bow_faces = len(faces)
    graph = bpy.context.evaluated_depsgraph_get()
    tree = BVHTree.FromPolygons(shaped(dress), [p.vertices[:] for p in dress.data.polygons])
    del graph
    for k in range(4):
        hit = tree.ray_cast(Vector((0, throat.y - 1, throat.z - .055 - k * .062)), Vector((0, 1, 0)))[0]
        if hit:
            blob(hit + Vector((0, -.002, 0)), (.0058, .0035, .0058))
    mesh = bpy.data.meshes.new("bow")
    mesh.from_pydata(verts, [], faces)
    mesh.uv_layers.new(name="UVMap")
    mesh.materials.append(cloth("ribbon", np.ones((32, 32, 3)) * np.power(np.array(ribbon), 1 / 2.2)))
    mesh.materials.append(cloth("buttons", np.ones((32, 32, 3)) * np.power(np.array(colour) * .55, 1 / 2.2)))
    for index, polygon in enumerate(mesh.polygons):
        polygon.material_index, polygon.use_smooth = (0 if index < bow_faces else 1), True
    bow = bpy.data.objects.new("Human.bow", mesh)
    bpy.context.collection.objects.link(bow)
    near = KDTree(len(dress.data.vertices))
    for i, p in enumerate(shaped(dress)):
        near.insert(p, i)
    near.balance()
    names = {g.index: g.name for g in dress.vertex_groups}
    bones = {b.name for b in rig.data.bones}
    for index, point in enumerate(verts):
        source = dress.data.vertices[near.find(point if index >= bow_faces else throat)[1]]
        for g in source.groups:
            if names[g.group] in bones:
                (bow.vertex_groups.get(names[g.group]) or bow.vertex_groups.new(name=names[g.group])).add([index], g.weight, "REPLACE")
    bow.parent = rig
    bow.modifiers.new("Armature", "ARMATURE").object = rig
    return collar, bow


def jacket(source, body, rig, colour, lining, hem=None):
    """Turns a plain long-sleeved top into an open zip jacket. The source garment is consumed."""
    matrix, mesh = source.matrix_world.copy(), source.data
    edit = bmesh.new()
    edit.from_mesh(mesh)
    edit.transform(matrix)
    edit.verts.ensure_lookup_table()
    # Keep the top: the connected piece that reaches the shoulders
    top = max(v.co.z for v in edit.verts)
    keep, queue = set(), [max(edit.verts, key=lambda v: v.co.z)]
    while queue:
        v = queue.pop()
        if v in keep:
            continue
        keep.add(v)
        queue += [e.other_vert(v) for e in v.link_edges]
    bmesh.ops.delete(edit, geom=[v for v in edit.verts if v not in keep], context="VERTS")
    bmesh.ops.subdivide_edges(edit, edges=edit.edges[:], cuts=1, use_grid_fill=True, smooth=.6)
    bmesh.ops.triangulate(edit, faces=[f for f in edit.faces if len(f.verts) > 4])
    edit.normal_update()
    torso = [v for v in edit.verts if abs(v.co.x) < .13]
    low = min(v.co.z for v in torso)
    waist = low + .065
    middle = sum((v.co for v in torso), Vector()) / len(torso)
    elbow = rig.matrix_world @ rig.data.bones["lowerarm_l"].head_local
    along = (rig.matrix_world @ rig.data.bones["hand_l"].head_local - elbow).normalized()
    elbow, along = Vector((abs(elbow.x), elbow.y, elbow.z)), Vector((abs(along.x), along.y, along.z))
    down_arm = lambda co: (Vector((abs(co.x), co.y, co.z)) - elbow).dot(along)
    wrist = max(down_arm(v.co) for v in edit.verts if abs(v.co.x) > .24)
    base = {v: v.co.copy() for v in edit.verts}
    for v in edit.verts:
        co, n = base[v], v.normal
        arm = max(0, min(1, (abs(co.x) - .19) / .05))
        puff = .017 * math.exp(-((co.z - waist - .055) / .05) ** 2) * (1 - arm)
        band = max(0, min(1, (waist - co.z) / .03)) * (1 - arm)
        far = wrist - down_arm(co) if arm else 1
        cuff = max(0, 1 - far / .05)
        sleeve = .012 * max(0, 1 - abs(far - .085) / .05)
        v.co = co + n * (.014 + puff + sleeve - .007 * band - .007 * min(1, cuff))
    # The open front
    front = lambda z: .030 + .050 * max(0, min(1, (z - waist) / (top - waist)))
    doomed = [v for v in edit.verts if v.co.y < middle.y and abs(v.co.x) < front(v.co.z) * .72 and abs(v.co.x) < .12]
    bmesh.ops.delete(edit, geom=doomed, context="VERTS")
    rim = [v for v in edit.verts if v.is_boundary and v.co.y < middle.y and abs(v.co.x) < front(v.co.z) + .03]
    for v in rim:
        v.co.x = math.copysign(front(v.co.z), v.co.x)
    edge = [e for e in edit.edges if e.is_boundary and all(v in set(rim) for v in e.verts)]
    lip = bmesh.ops.extrude_edge_only(edit, edges=edge)
    for v in [g for g in lip["geom"] if isinstance(g, bmesh.types.BMVert)]:
        v.co += Vector((math.copysign(.006, v.co.x), .010, 0))
    bmesh.ops.smooth_vert(edit, verts=[v for v in edit.verts if not v.is_boundary], factor=.35, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    edit.transform(matrix.inverted())
    edit.to_mesh(mesh)
    edit.free()
    source.name = "Human.jacket"

    size = 2048
    place, known = positions(mesh, size)
    shift = np.array(matrix.translation)
    x, y, z = (place[..., i] * matrix.to_scale()[i] + shift[i] for i in range(3))
    reach = np.maximum(np.abs(x), 0)
    tone = np.power(np.array(colour), 1 / 2.2)
    dark = tone * .62
    weave = 1 + .03 * np.sin(x * 5200) * np.sin(z * 5200)
    fold = 1 + .05 * np.sin(z * 34 + 3 * np.sin(x * 21)) * np.sin(x * 26 + y * 18)
    pixels = tone * (weave * fold)[..., None]
    angle = np.arctan2(x, -(y - middle.y))
    on_arm = reach > .22
    band = (z < waist) & ~on_arm
    pixels[band] = (tone * .80 * (.78 + .30 * np.abs(np.sin(angle * 75)))[..., None])[band]
    forearm = (reach - elbow.x) * along.x + (y - elbow.y) * along.y + (z - elbow.z) * along.z
    cuffs = on_arm & (forearm > wrist - .052)
    across = along.cross(Vector((0, 1, 0))).normalized()
    ring = np.arctan2((reach - elbow.x) * across.x + (y - elbow.y) * across.y + (z - elbow.z) * across.z, y - elbow.y - forearm * along.y)
    pixels[cuffs] = (tone * .80 * (.78 + .30 * np.abs(np.sin(ring * 26)))[..., None])[cuffs]

    def seam(mask):
        pixels[mask] = dark
    seam(~on_arm & (np.abs(z - waist) < .0016))
    seam(on_arm & (np.abs(forearm - wrist + .052) < .0016))
    seam((np.abs(reach - .185) < .0014) & (z > top - .27))
    ahead = (y < middle.y) & ~on_arm
    pocket = np.abs((z - waist - .115) - (reach - .115) * -1.7) < .0032
    seam(ahead & pocket & (np.abs(z - waist - .115) < .062))
    gap = .030 + .050 * np.clip((z - waist) / (top - waist), 0, 1)
    seam(ahead & (np.abs(reach - gap - .021) < .0012))
    zipper = ahead & (reach < gap + .0065) & (z > low)
    pixels[zipper] = (np.array((.60, .56, .46)) * (.62 + .38 * (np.sin(z * 2300) > 0))[..., None])[zipper]
    pixels[~known] = tone
    mesh.materials.clear()
    mesh.materials.append(cloth("jacket", pixels))
    for polygon in mesh.polygons:
        polygon.material_index = 0

    neck = Neck(body, rig)
    count = 48
    lines = [(-.26, .030, 0), (-.05, .027, 0), (.16, .026, 0), (.30, .029, 0), (.33, .036, 0), (.24, .046, 0), (.02, .057, 0), (-.16, .066, 0), (-.17, .062, 0)]
    gapped = []
    for up, gap_, _ in lines:
        ring_ = neck.ring(up, gap_, count)
        gapped.append([ring_[k % count] for k in range(5, count - 4)])
    points = [[p + Vector((0, -.012 * (1 if i > 4 else 0) * (abs(k - len(r) / 2) / (len(r) / 2)) ** 4, -.022 * (1 if i > 4 else 0) * (abs(k - len(r) / 2) / (len(r) / 2)) ** 5)) for k, p in enumerate(r)] for i, r in enumerate(gapped)]
    plain_cloth = np.ones((256, 256, 3)) * tone
    plain_cloth[:, :5] = plain_cloth[:, -5:] = dark
    collar = rings_to_mesh("collar", points, cloth("collar", plain_cloth), rig, neck, closed=False)
    source["waist"] = waist
    return source, collar
