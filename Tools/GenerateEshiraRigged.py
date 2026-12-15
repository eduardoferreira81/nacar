"""Build a first rigged 3D Eshira asset and export a Unity-ready FBX.

Run with Blender 5.3.1:
  blender --background --python Tools/GenerateEshiraRigged.py

The model is a hand-authored procedural blockout guided by the original Nácar
character art. It deliberately uses separate rigid-weighted costume pieces so
the first pass stays deterministic and easy to replace with refined sculpting.
"""

import bpy
import bmesh
import math
import os
import sys
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from CharacterSurfaceUV import ensure_surface_uv


ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SOURCE_DIR = os.path.join(ROOT, "Assets", "Art", "Characters", "Eshira")
RESOURCE_DIR = os.path.join(ROOT, "Assets", "Resources", "Characters", "Models")
PREVIEW_DIR = os.path.join(ROOT, "..", "..", "work", "ArtProof", "Characters")
os.makedirs(SOURCE_DIR, exist_ok=True)
os.makedirs(RESOURCE_DIR, exist_ok=True)
os.makedirs(PREVIEW_DIR, exist_ok=True)


def reset_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for datablocks in (bpy.data.meshes, bpy.data.curves, bpy.data.materials,
                       bpy.data.armatures, bpy.data.actions, bpy.data.cameras,
                       bpy.data.lights):
        for data in list(datablocks):
            if data.users == 0:
                datablocks.remove(data)


def make_material(name, color, metallic=0.0, roughness=0.4, emission=None):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*color, 1.0)
    shader.inputs["Metallic"].default_value = metallic
    shader.inputs["Roughness"].default_value = roughness
    if emission:
        shader.inputs["Emission Color"].default_value = (*emission, 1.0)
        shader.inputs["Emission Strength"].default_value = 1.25
    return mat


MATS = {}


def mesh_object(name, verts, faces, material, bone, smooth=True):
    mesh = bpy.data.meshes.new(name + " Mesh")
    mesh.from_pydata(verts, [], faces)
    bm=bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    mesh.materials.append(MATS[material])
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    if smooth:
        for poly in mesh.polygons:
            poly.use_smooth = True
    obj["deform_bone"] = bone
    return obj


def sphere(name, center, radii, material, bone, segments=24, rings=16):
    cx, cy, cz = center
    rx, ry, rz = radii
    verts, faces = [], []
    for row in range(rings + 1):
        phi = math.pi * row / rings
        for col in range(segments):
            theta = math.tau * col / segments
            verts.append((cx + rx * math.sin(phi) * math.cos(theta),
                          cy + ry * math.sin(phi) * math.sin(theta),
                          cz + rz * math.cos(phi)))
    for row in range(rings):
        for col in range(segments):
            a = row * segments + col
            b = row * segments + (col + 1) % segments
            c = (row + 1) * segments + (col + 1) % segments
            d = (row + 1) * segments + col
            faces.append((a, b, c, d))
    return mesh_object(name, verts, faces, material, bone)


def tapered_form(name, profile, material, bone, segments=32, phase=0.0):
    """Profile is a sequence of (z, radius_x, radius_y, center_y)."""
    verts, faces = [], []
    for z, rx, ry, cy in profile:
        for i in range(segments):
            a = math.tau * i / segments + phase
            verts.append((math.cos(a) * rx, cy + math.sin(a) * ry, z))
    for row in range(len(profile) - 1):
        for col in range(segments):
            a = row * segments + col
            b = row * segments + (col + 1) % segments
            c = (row + 1) * segments + (col + 1) % segments
            d = (row + 1) * segments + col
            faces.append((a, b, c, d))
    faces.append(tuple(reversed(range(segments))))
    faces.append(tuple((len(profile) - 1) * segments + i for i in range(segments)))
    return mesh_object(name, verts, faces, material, bone)


def sculpted_head(name, center, material, bone):
    """Jaw, cheekbones and brow shaped in rings. The face points along +Y."""
    cx, cy, cz = center
    # Height, width, front depth, rear depth. The jaw narrows toward the chin.
    profile = [(-.205,.035,.070,.065),(-.185,.075,.105,.085),
               (-.145,.115,.121,.113),(-.095,.133,.132,.130),
               (-.040,.155,.140,.144),(.015,.158,.143,.150),
               (.065,.151,.140,.148),(.105,.147,.145,.140),
               (.150,.133,.130,.126),(.185,.092,.092,.090),(.200,.025,.035,.035)]
    verts, faces = [], []
    sides = 48
    for z, width, front, back in profile:
        for i in range(sides):
            a = math.tau*i/sides
            s = math.sin(a)
            # Flatten the frontal planes slightly to support the eyelids.
            depth = front * s**.72 if s >= 0 else -back * (-s)**.95
            verts.append((cx+width*math.cos(a), cy+depth, cz+z))
    for row in range(len(profile)-1):
        for i in range(sides):
            a=row*sides+i; b=row*sides+(i+1)%sides
            faces.append((a,b,b+sides,a+sides))
    faces.extend((tuple(reversed(range(sides))),
                  tuple((len(profile)-1)*sides+i for i in range(sides))))
    return mesh_object(name, verts, faces, material, bone)


def segment(name, start, end, radius, material, bone, radius_end=None, sides=16):
    start, end = Vector(start), Vector(end)
    axis = end - start
    if axis.length < 1e-5:
        return None
    direction = axis.normalized()
    reference = Vector((0, 0, 1)) if abs(direction.z) < 0.92 else Vector((0, 1, 0))
    u = direction.cross(reference).normalized()
    v = direction.cross(u).normalized()
    verts, faces = [], []
    radius_end = radius if radius_end is None else radius_end
    for step in range(5):
        t = step / 4.0
        center = start.lerp(end, t)
        r = radius * (1 - t) + radius_end * t
        for i in range(sides):
            a = math.tau * i / sides
            point = center + r * (math.cos(a) * u + math.sin(a) * v)
            verts.append(tuple(point))
    for row in range(4):
        for col in range(sides):
            a = row * sides + col
            b = row * sides + (col + 1) % sides
            c = (row + 1) * sides + (col + 1) % sides
            d = (row + 1) * sides + col
            faces.append((a, b, c, d))
    faces.append(tuple(reversed(range(sides))))
    faces.append(tuple(4 * sides + i for i in range(sides)))
    return mesh_object(name, verts, faces, material, bone)


def torus(name, center, major, minor, material, bone, plane="front", steps=48, sides=10, solid=False):
    cx, cy, cz = center
    verts, faces = [], []
    for i in range(steps):
        a = math.tau * i / steps
        if plane == "front":
            ux, uy, uz = math.cos(a), 0.0, math.sin(a)
        elif plane == "side":
            ux, uy, uz = 0.0, math.cos(a), math.sin(a)
        else:
            ux, uy, uz = math.cos(a), math.sin(a), 0.0
        centerline = Vector((cx + major * ux, cy + major * uy, cz + major * uz))
        normal = Vector((ux, uy, uz))
        # The tube cross-section lies in the radial/axis plane. The
        # circumferential direction is already supplied by the next ring.
        if plane == "front":
            tangent = Vector((0, 1, 0))
        elif plane == "side":
            tangent = Vector((1, 0, 0))
        else:
            tangent = Vector((0, 0, 1))
        for j in range(sides):
            b = math.tau * j / sides
            point = centerline + minor * (math.cos(b) * normal + math.sin(b) * tangent)
            verts.append(tuple(point))
    for i in range(steps):
        for j in range(sides):
            a = i * sides + j
            b = i * sides + (j + 1) % sides
            c = ((i + 1) % steps) * sides + (j + 1) % sides
            d = ((i + 1) % steps) * sides + j
            faces.append((a, b, c, d))
    return mesh_object(name, verts, faces, material, bone)


def ribbon(name, points, width, material, bone):
    verts, faces = [], []
    for i, point in enumerate(points):
        p = Vector(point)
        tangent = Vector(points[min(i + 1, len(points) - 1)]) - Vector(points[max(0, i - 1)])
        tangent.z = 0
        if tangent.length < 1e-5:
            tangent = Vector((1, 0, 0))
        side = Vector((-tangent.y, tangent.x, 0)).normalized() * width * 0.5
        verts.extend((tuple(p - side), tuple(p + side)))
    for i in range(len(points) - 1):
        a = i * 2
        faces.append((a, a + 1, a + 3, a + 2))
    return mesh_object(name, verts, faces, material, bone, smooth=False)


def curved_tube(name, points, radius, material, bone, radii=None):
    """A smoothed, rigged ornamental strand or braid made from a Bezier curve."""
    curve=bpy.data.curves.new(name + " Curve", "CURVE")
    curve.dimensions="3D"
    curve.resolution_u=16
    curve.bevel_depth=radius
    curve.bevel_resolution=4
    curve.use_fill_caps=True
    spline=curve.splines.new("BEZIER")
    spline.bezier_points.add(len(points)-1)
    for index, point in enumerate(points):
        control=spline.bezier_points[index]
        control.co=point
        control.handle_left_type="AUTO"
        control.handle_right_type="AUTO"
        if radii:
            control.radius=radii[index]
    obj=bpy.data.objects.new(name,curve)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(MATS[material])
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active=obj
    bpy.ops.object.convert(target="MESH")
    obj=bpy.context.object
    for polygon in obj.data.polygons:
        polygon.use_smooth=True
    obj["deform_bone"]=bone
    return obj


def curved_ribbon(name, points, width, material, bone):
    """A broad, double-sided cloth strap following a 3D path across the torso."""
    verts=[]
    for layer in (0,1):
        y_offset=.008 if layer==0 else -.008
        for index, point in enumerate(points):
            tangent=Vector(points[min(index+1,len(points)-1)])-Vector(points[max(index-1,0)])
            side=Vector((-tangent.z,0,tangent.x))
            if side.length<1e-5:
                side=Vector((1,0,0))
            side.normalize()
            point=Vector(point)+Vector((0,y_offset,0))
            verts.extend((tuple(point-side*width*.5),tuple(point+side*width*.5)))
    faces=[]
    count=len(points)
    for index in range(count-1):
        a=index*2
        b=(index+1)*2
        faces.append((a,a+1,b+1,b))
        aa=2*count+a
        bb=2*count+b
        faces.append((aa,bb,bb+1,aa+1))
        faces.append((a,b,bb,aa))
        faces.append((a+1,aa+1,bb+1,b+1))
    faces.extend(((0,2*count,2*count+1,1),(2*count-2,2*count-1,4*count-1,4*count-2)))
    return mesh_object(name,verts,faces,material,bone,smooth=True)


def flowing_cloth_panel(name, rows, material, bone, columns=8):
    """A softly curved, closed cloth sheet; rows are (center_x, center_y, z, half_width)."""
    verts=[]
    front_count=len(rows)*(columns+1)
    for layer in (0,1):
        depth=.018 if layer else 0.0
        for row_index,(center_x,center_y,z,half_width) in enumerate(rows):
            for col in range(columns+1):
                u=-1.0+2.0*col/columns
                # A shallow convex bow catches the rim light and avoids a paper-flat silhouette.
                bulge=.035*(1.0-u*u)
                verts.append((center_x+u*half_width,center_y+bulge-depth,z))
    faces=[]
    stride=columns+1
    for row in range(len(rows)-1):
        for col in range(columns):
            a=row*stride+col
            b=a+stride
            faces.append((a,a+1,b+1,b))
            aa=front_count+a
            bb=front_count+b
            faces.append((aa,bb,bb+1,aa+1))
    for col in range(columns):
        faces.append((col,front_count+col,front_count+col+1,col+1))
        a=(len(rows)-1)*stride+col
        faces.append((a,a+1,front_count+a+1,front_count+a))
    for row in range(len(rows)-1):
        a=row*stride
        b=a+stride
        faces.append((a,b,front_count+b,front_count+a))
        a=row*stride+columns
        b=a+stride
        faces.append((a,front_count+a,front_count+b,b))
    return mesh_object(name,verts,faces,material,bone)


def build_armature():
    data = bpy.data.armatures.new("Eshira Tide Rig")
    arm = bpy.data.objects.new("Eshira_Rig", data)
    bpy.context.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm
    arm.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")
    bones = {
        "root": ((0, 0, 0.0), (0, 0, 0.25), None),
        "pelvis": ((0, 0, 0.72), (0, 0, 1.0), "root"),
        "spine": ((0, 0, 0.94), (0, 0, 1.42), "pelvis"),
        "chest": ((0, 0, 1.38), (0, 0, 1.68), "spine"),
        "neck": ((0, 0, 1.62), (0, 0, 1.80), "chest"),
        "head": ((0, 0, 1.76), (0, 0, 2.18), "neck"),
        "eye.L": ((-.061,.165,2.0),(-.061,.165,2.05),"head"),
        "eye.R": ((.061,.165,2.0),(.061,.165,2.05),"head"),
        "upper_arm.L": ((-0.23, 0, 1.60), (-0.43, 0, 1.36), "chest"),
        "forearm.L": ((-0.43, 0, 1.36), (-0.53, 0.04, 1.12), "upper_arm.L"),
        "hand.L": ((-0.53, 0.04, 1.12), (-0.58, 0.10, 1.02), "forearm.L"),
        "upper_arm.R": ((0.23, 0, 1.60), (0.45, 0, 1.38), "chest"),
        "forearm.R": ((0.45, 0, 1.38), (0.57, 0.12, 1.16), "upper_arm.R"),
        "hand.R": ((0.57, 0.12, 1.16), (0.62, 0.16, 1.04), "forearm.R"),
        "thigh.L": ((-0.13, 0, 0.78), (-0.15, 0, 0.43), "pelvis"),
        "shin.L": ((-0.15, 0, 0.43), (-0.15, 0, 0.15), "thigh.L"),
        "foot.L": ((-0.15, 0, 0.15), (-0.15, 0.18, 0.09), "shin.L"),
        "thigh.R": ((0.13, 0, 0.78), (0.15, 0, 0.43), "pelvis"),
        "shin.R": ((0.15, 0, 0.43), (0.15, 0, 0.15), "thigh.R"),
        "foot.R": ((0.15, 0, 0.15), (0.15, 0.18, 0.09), "shin.R"),
    }
    for name, (head, tail, parent) in bones.items():
        bone = data.edit_bones.new(name)
        bone.head, bone.tail = head, tail
        if parent:
            bone.parent = data.edit_bones[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    arm.show_in_front = True
    arm["rig_notes"] = "18-bone custom rigid-weighted first-pass rig; replace with refined deformation weights during character polish."
    return arm


def attach_rig(arm, objects):
    for obj in objects:
        bone = obj.get("deform_bone", "spine")
        group = obj.vertex_groups.new(name=bone)
        group.add(list(range(len(obj.data.vertices))), 1.0, "REPLACE")
        modifier = obj.modifiers.new("Eshira Armature", "ARMATURE")
        modifier.object = arm
        obj.parent = arm


def join_skin_meshes(objects):
    """Keep the export to one skinned renderer for mobile-friendly draw calls."""
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.join()
    result=objects[0]
    result.name="Eshira_SkinnedMesh"
    armature_modifiers=[modifier for modifier in result.modifiers if modifier.type=="ARMATURE"]
    if len(armature_modifiers)>1:
        for modifier in armature_modifiers[1:]:
            result.modifiers.remove(modifier)
    ensure_surface_uv(result.data)
    return result


def key_pose(arm, frame, pose):
    bpy.context.scene.frame_set(frame)
    for name, rotation in pose.items():
        bone = arm.pose.bones[name]
        bone.rotation_mode = "XYZ"
        bone.rotation_euler = rotation
        bone.keyframe_insert(data_path="rotation_euler", frame=frame, group=name)


def make_animations(arm):
    scene = bpy.context.scene
    idle = bpy.data.actions.new("Eshira_Idle")
    arm.animation_data_create()
    arm.animation_data.action = idle
    neutral={name:(0,0,0) for name in ("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")}
    key_pose(arm, 1, neutral)
    key_pose(arm, 21, {"chest": (0.018, 0, 0), "head": (0, 0, -0.025), "upper_arm.R": (0.02, 0, 0.035)})
    key_pose(arm, 41, {"chest": (0, 0, 0), "head": (0, 0, 0), "upper_arm.R": (0, 0, 0)})
    key_pose(arm, 61, {"chest": (-0.018, 0, 0), "head": (0, 0, 0.025), "upper_arm.R": (-0.02, 0, -0.035)})
    key_pose(arm, 81, {"chest": (0, 0, 0), "head": (0, 0, 0), "upper_arm.R": (0, 0, 0)})
    # Eye bones point upward, so local Y scales the vertical opening.
    for side in ("L","R"):
        eye=arm.pose.bones["eye."+side]
        for frame,opening in ((1,1),(28,1),(30,.07),(32,1),(63,1),(65,.07),(67,1),(81,1)):
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
        eye.scale=(1,1,1)
    cast = bpy.data.actions.new("Eshira_Cast")
    arm.animation_data.action = cast
    key_pose(arm, 1, neutral)
    key_pose(arm, 8, {"upper_arm.R": (0, -0.42, -0.18), "forearm.R": (0, -0.35, 0.08), "upper_arm.L": (0, 0.32, 0.16), "forearm.L": (0, 0.22, -0.1), "chest": (0.05, 0, 0)})
    key_pose(arm, 16, {"upper_arm.R": (0, -0.78, -0.12), "forearm.R": (0, -0.48, 0.06), "upper_arm.L": (0, 0.58, 0.12), "forearm.L": (0, 0.45, -0.08), "chest": (0.10, 0, 0)})
    key_pose(arm, 28, {"upper_arm.R": (0, -0.30, 0.06), "forearm.R": (0, -0.20, 0), "upper_arm.L": (0, 0.18, 0.04), "forearm.L": (0, 0.16, 0), "chest": (0.035, 0, 0)})
    key_pose(arm, 40, {})
    for side in ("L","R"):
        eye=arm.pose.bones["eye."+side]
        for frame,opening in ((1,1),(19,1),(21,.07),(23,1),(40,1)):
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
        eye.scale=(1,1,1)
    arm.animation_data.action = idle
    scene.frame_start, scene.frame_end = 1, 81
    idle.use_fake_user = True
    cast.use_fake_user = True


def build_character():
    MATS.update({
        "skin": make_material("Skin - warm porcelain", (0.62, 0.35, 0.23), 0.0, 0.38),
        "hair": make_material("Hair - deep tide ink", (0.035, 0.025, 0.065), 0.05, 0.28),
        "hair_sheen": make_material("Hair - warm umber highlights", (0.20, 0.095, 0.065), 0.02, 0.36),
        "hair_pearl": make_material("Hair - silver tide strands", (0.67, 0.68, 0.59), 0.20, 0.30),
        "teal": make_material("Mantle - deep sea glass", (0.015, 0.22, 0.23), 0.26, 0.27),
        "teal_light": make_material("Mantle - woven highlights", (0.045, 0.39, 0.37), 0.14, 0.34),
        "sash": make_material("Sash - deep tide silk", (0.025, 0.15, 0.15), 0.02, 0.66),
        "ivory": make_material("Shell - moonlit nacre", (0.78, 0.78, 0.66), 0.32, 0.22),
        "ivory_light": make_material("Shell - pale facets", (0.94, 0.87, 0.70), 0.24, 0.24),
        "gold": make_material("Bronze - aged meridian brass", (0.72, 0.42, 0.16), 0.16, 0.36),
        "gold_light": make_material("Bronze - polished edges", (0.94, 0.67, 0.29), 0.22, 0.28, (0.1,.035,.008)),
        "mint": make_material("Magic - tidal pearl", (0.15, 0.75, 0.68), 0.16, 0.18, (0.12, 0.85, 0.72)),
        "dark": make_material("Cloth - abyss lining", (0.035, 0.075, 0.08), 0.06, 0.46),
        "eye": make_material("Eyes - pearl white", (0.93, 0.83, 0.68), 0.03, 0.28),
        "iris": make_material("Eyes - deep jade", (0.035, 0.19, 0.18), 0.04, 0.22),
        "rose": make_material("Face - tide rose", (0.58, 0.20, 0.18), 0.0, 0.42),
    })
    parts = []
    # Silhouette: shell-blue split robe, nacre shoulder mantle, bronze astrolabe.
    tapered_form("Eshira | tidal overskirt", [(.20,.38,.28,0),(.38,.45,.30,0),(.64,.37,.26,0),(.95,.27,.20,0),(1.09,.23,.19,0)], "teal", "pelvis", 40, math.pi/8)
    flowing_cloth_panel("Eshira | ivory front panel",[(0,.19,1.09,.095),(0,.25,.78,.14),
        (0,.29,.45,.19),(0,.285,.23,.18)],"ivory_light","pelvis",14)
    flowing_cloth_panel("Eshira | left mantle panel",[(-.14,.15,1.05,.07),(-.21,.19,.77,.13),
        (-.26,.23,.44,.15),(-.24,.22,.24,.13)],"teal_light","pelvis",12)
    # Under-tunic and articulated torso.
    sphere("Eshira | waist", (0,0,.99), (.26,.19,.24), "teal", "spine")
    tapered_form("Eshira | fitted bodice", [(1.08,.22,.16,0),(1.26,.30,.19,0),(1.47,.34,.18,0),(1.61,.25,.15,0)], "ivory", "chest", 32)
    sphere("Eshira | chest mantle", (0,.01,1.51), (.37,.19,.18), "teal", "chest")
    torus("Eshira | waist meridian clasp", (0,.01,1.08), .255, .027, "gold", "pelvis", "horizontal", 40, 8)
    sphere("Eshira | central tide brooch", (0,.205,1.12), (.085,.035,.105), "gold_light", "pelvis", 20, 12)
    sphere("Eshira | brooch pearl", (0,.24,1.125), (.042,.023,.055), "mint", "pelvis", 20, 12)
    sash_a=[(-.235,.10,1.56),(-.17,.18,1.43),(-.06,.196,1.30),(.08,.18,1.20),(.20,.12,1.11)]
    sash_b=[(.235,.10,1.56),(.17,.18,1.43),(.06,.196,1.30),(-.08,.18,1.20),(-.20,.12,1.11)]
    curved_ribbon("Eshira | crossed tide silk sash A",sash_a,.075,"sash","chest")
    curved_ribbon("Eshira | crossed tide silk sash B",sash_b,.055,"teal_light","chest")
    for path,index in ((sash_a,0),(sash_b,1)):
        curved_tube("Eshira | gold sash stitch %d" % index,path,.006,"gold_light","chest",[.25,.65,.7,.65,.25])
    for side in (-1,1):
        seam=[(side*.20,.22,.96),(side*.25,.235,.80),(side*.28,.24,.62),(side*.24,.25,.43),(side*.17,.255,.30)]
        curved_tube("Eshira | robe embroidered hem %s" % side,seam,.010,"gold_light","pelvis",[.2,.8,1,.7,.12])
    spiral=[]
    for index in range(49):
        t=math.tau*1.5*index/48
        radius=.008+.045*index/48
        spiral.append((-.105+math.cos(t)*radius,.285,.73+math.sin(t)*radius))
    curved_tube("Eshira | robe spiral embroidery",spiral,.009,"gold_light","pelvis",[.15+.85*index/48 for index in range(49)])
    sphere("Eshira | hanging pearl charm",(-.23,.24,.96),(.032,.028,.048),"mint","pelvis",16,10)

    # Long tail mantle, modeled as two thick swept shells rather than a flat plane.
    tapered_form("Eshira | left flowing mantle", [(.34,.24,.12,-.08),(.57,.37,.12,-.11),(.90,.34,.09,-.10),(1.23,.28,.08,-.07),(1.55,.24,.08,-.03)], "teal", "spine", 20, math.pi/2)
    ribbon("Eshira | mantle gold seam", [(-.26,-.13,.39),(-.31,-.17,.70),(-.23,-.14,1.02),(-.17,-.12,1.38),(-.12,-.1,1.53)], .022, "gold_light", "spine")
    flowing_cloth_panel("Eshira | asymmetrical tide mantle",
                        [(.28,-.11,1.66,.10),(.39,-.12,1.34,.20),(.60,-.11,.88,.32),(.73,-.07,.42,.37)],
                        "teal_light","chest",10)
    curved_tube("Eshira | mantle gilded edge",
                [(.30,-.055,1.62),(.54,-.045,1.23),(.84,-.035,.82),(1.08,-.025,.43)],
                .012,"gold_light","chest",[.2,.75,1,.1])
    curved_tube("Eshira | mantle spiral seal",
                [(.79,-.025,.72),(.84,-.02,.69),(.88,-.016,.74),(.84,-.012,.79),(.78,-.008,.76)],
                .010,"gold_light","chest",[.2,.8,1,.6,.1])

    # Neck, face and distinctive spiral crown.
    segment("Eshira | neck", (0,0,1.64), (0,0,1.84), .075, "skin", "neck", .068, 18)
    sculpted_head("Eshira | face", (0,.015,1.98), "skin", "head")
    sphere("Eshira | hair cap", (0,-.035,2.085), (.178,.14,.145), "hair", "head", 28, 16)
    for side in (-1,1):
        curved_tube("Eshira | flowing hair lock outer %s" % side,
                    [(side*.105,-.075,2.13),(side*.205,-.095,2.01),(side*.29,-.065,1.82),(side*.34,-.025,1.58),(side*.30,.015,1.36)],
                    .072,"hair","head",[1.05,1.0,.83,.55,.12])
        curved_tube("Eshira | flowing hair lock inner %s" % side,
                    [(side*.115,.065,2.12),(side*.17,.135,2.00),(side*.21,.155,1.83),(side*.27,.12,1.65)],
                    .042,"hair_sheen","head",[.9,.8,.52,.08])
        curved_tube("Eshira | hair ribbon highlight %s" % side,
                    [(side*.135,-.137,2.085),(side*.22,-.151,1.98),(side*.285,-.116,1.80),(side*.327,-.074,1.63)],
                    .012,"hair_pearl","head",[.5,.8,.55,.08])
    for side in (-1,1):
        sphere("Eshira | cheek curl", (side*.145,-.015,1.96), (.062,.12,.20), "hair", "head", 18, 12)
        eye_bone="eye."+("L" if side<0 else "R")
        sphere("Eshira | eye white", (side*.061,.158,2.005), (.029,.016,.018), "eye", eye_bone, 18, 12)
        sphere("Eshira | iris", (side*.061,.173,2.005), (.014,.009,.015), "iris", eye_bone, 16, 10)
        sphere("Eshira | eye glint", (side*.056,.180,2.011), (.004,.003,.005), "ivory_light", eye_bone, 10, 7)
        segment("Eshira | brow", (side*.09,.151,2.043), (side*.035,.166,2.047), .009, "hair", "head", .007, 10)
        curved_tube("Eshira | upper eyelid", [(side*.034,.159,2.005),(side*.052,.173,2.022),
                    (side*.073,.168,2.020),(side*.091,.154,2.006)],
                    .005,"hair",eye_bone,[.2,.9,.8,.1])
        curved_tube("Eshira | lower eyelid", [(side*.035,.159,1.999),(side*.060,.172,1.987),
                    (side*.087,.154,1.999)],.004,"rose",eye_bone,[.1,.8,.1])
        sphere("Eshira | cheek warmth", (side*.091,.135,1.96), (.027,.012,.018), "rose", "head", 12, 8)
        sphere("Eshira | shell earring", (side*.168,.02,1.89), (.035,.042,.06), "gold_light", "head", 16, 10)
        sphere("Eshira | earring pearl", (side*.175,.055,1.83), (.025,.026,.032), "mint", "head", 14, 9)
        # Long sculpted hair locks frame the cheek and stream past the shoulder.
        segment("Eshira | long hair lock", (side*.12,-.10,2.04), (side*.26,-.14,1.60), .055, "hair", "head", .026, 14)
        segment("Eshira | trailing hair lock", (side*.21,-.12,1.72), (side*.31,-.10,1.12), .043, "hair", "head", .013, 12)
        segment("Eshira | temple curl", (side*.13,.09,2.11), (side*.11,.135,2.025), .035, "hair", "head", .021, 12)
    sphere("Eshira | nose bridge", (0,.158,1.998), (.012,.016,.039), "skin", "head", 18, 12)
    sphere("Eshira | nose tip", (0,.174,1.975), (.018,.019,.017), "skin", "head", 18, 12)
    curved_tube("Eshira | upper lip",[(-.026,.143,1.934),(-.010,.151,1.940),
                (0,.154,1.936),(.010,.151,1.940),(.026,.143,1.934)],
                .005,"rose","head",[.1,.8,.7,.8,.1])
    curved_tube("Eshira | lower lip",[(-.023,.144,1.931),(0,.153,1.927),(.023,.144,1.931)],
                .005,"rose","head",[.1,1,.1])
    sphere("Eshira | brow diadem", (0,.105,2.145), (.20,.048,.056), "gold", "head", 24, 12)
    torus("Eshira | spiral crown", (0,.10,2.22), .105, .024, "gold_light", "head", "front", 36, 8)
    sphere("Eshira | crown pearl", (0,.125,2.22), (.045,.032,.045), "mint", "head", 16, 10)
    curved_tube("Eshira | crown braided circlet",
                [(-.17,.13,2.17),(-.12,.16,2.205),(-.06,.17,2.22),(0,.17,2.225),(.06,.17,2.22),(.12,.16,2.205),(.17,.13,2.17)],
                .012,"gold_light","head",[.3,.8,1,1,1,.8,.3])

    # Arms with layered shell pauldrons, vambraces and articulated hands.
    for side, suffix in ((-1,"L"),(1,"R")):
        shoulder = (side*.28,0,1.60)
        elbow = (side*.42,.015,1.34)
        wrist = (side*.52,.07,1.12)
        hand = (side*.57,.13,1.05)
        arm_bone = "upper_arm."+suffix
        fore_bone = "forearm."+suffix
        hand_bone = "hand."+suffix
        sphere("Eshira | shoulder joint "+suffix, shoulder, (.13,.15,.15), "teal_light", "chest")
        segment("Eshira | sleeve "+suffix, shoulder, elbow, .105, "teal", arm_bone, .082)
        sphere("Eshira | elbow "+suffix, elbow, (.073,.078,.073), "skin", fore_bone)
        torus("Eshira | elbow cuff "+suffix, elbow, .077, .013, "gold_light", fore_bone, "side", 20, 7)
        segment("Eshira | forearm guard "+suffix, elbow, wrist, .072, "ivory", fore_bone, .056)
        torus("Eshira | cuff "+suffix, wrist, .073, .018, "gold_light", fore_bone, "side", 24, 8)
        segment("Eshira | palm "+suffix, wrist, hand, .065, "skin", hand_bone, .075)
        for finger in range(3):
            offset = (finger-1)*.038
            segment("Eshira | finger %d %s" % (finger,suffix),
                    (side*.57+offset,.14,1.06), (side*.59+offset,.18,1.005), .015,
                    "skin", hand_bone, .009, 8)
        if side < 0:
            # Open hand radiates a small shell-lens in combat.
            sphere("Eshira | palm tide mote", (side*.66,.22,1.13), (.065,.055,.065), "mint", hand_bone, 18, 12)
        else:
            sphere("Eshira | shell pauldron", (side*.31,.015,1.67), (.17,.15,.105), "ivory_light", "chest", 24, 14)
            sphere("Eshira | pauldron lower plate", (side*.31,.13,1.63), (.125,.06,.085), "ivory", "chest", 20, 12)
            torus("Eshira | pauldron rim", (side*.31,.02,1.67), .135, .014, "gold_light", "chest", "horizontal", 28, 8)
            sphere("Eshira | pauldron spiral", (side*.31,.18,1.69), (.055,.022,.06), "gold", "chest", 16, 10)

    # Legs and leather boots remain visible below the split skirt.
    for side, suffix in ((-1,"L"),(1,"R")):
        hip=(side*.14,0,.77); knee=(side*.15,0,.42); ankle=(side*.15,.01,.16)
        segment("Eshira | stocking "+suffix, hip, knee, .09, "dark", "thigh."+suffix, .072)
        sphere("Eshira | knee "+suffix, knee, (.075,.075,.075), "gold", "shin."+suffix, 16, 10)
        segment("Eshira | shin "+suffix, knee, ankle, .065, "teal_light", "shin."+suffix, .048)
        sphere("Eshira | boot "+suffix, (side*.15,.055,.12), (.105,.20,.115), "dark", "foot."+suffix)
        segment("Eshira | boot guard "+suffix, (side*.15,.14,.13), (side*.15,.10,.28), .075, "gold", "shin."+suffix, .055)
        sphere("Eshira | boot pearl "+suffix, (side*.15,.24,.12), (.025,.018,.028), "mint", "foot."+suffix, 12, 8)

    # Astrolabe staff in Eshira's right hand: a distinct gameplay silhouette.
    staff_bone="hand.R"
    segment("Eshira | astrolabe staff haft", (.68,.12,.96), (.84,.14,2.02), .034, "gold", staff_bone, .025, 12)
    for z in (.98,1.08,1.70,1.80):
        torus("Eshira | staff binding", (.68+(z-.96)*.15,.13,z), .052, .012, "gold_light", staff_bone, "horizontal", 20, 8)
    sphere("Eshira | astrolabe core", (.84,.15,2.08), (.105,.095,.12), "mint", staff_bone, 24, 16)
    torus("Eshira | astrolabe meridian", (.84,.15,2.08), .19, .022, "gold_light", staff_bone, "front", 40, 8)
    instrument=torus("Eshira | astrolabe cross-ring", (.84,.15,2.08), .145, .015, "ivory_light", staff_bone, "side", 40, 8)
    # Decorative floating orbit pearls on the staff head.
    for i in range(4):
        a=math.tau*i/4
        sphere("Eshira | orbit pearl %d" % i,
               (.84+math.cos(a)*.22,.15,2.08+math.sin(a)*.22),(.035,.035,.035),
               "gold_light" if i%2 else "mint",staff_bone,14,9)

    arm = build_armature()
    mesh_parts=[obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    attach_rig(arm, mesh_parts)
    join_skin_meshes(mesh_parts)
    make_animations(arm)
    arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    return arm


def setup_preview(arm):
    scene=bpy.context.scene
    scene.render.engine="CYCLES"
    scene.cycles.samples=32
    scene.render.resolution_x=1000
    scene.render.resolution_y=1300
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format="PNG"
    scene.render.film_transparent=True
    scene.world.color=(0.035,0.065,0.08)
    camera_data=bpy.data.cameras.new("Eshira portrait camera")
    camera=bpy.data.objects.new("Eshira portrait camera",camera_data)
    bpy.context.collection.objects.link(camera)
    camera.location=(3.0,7.2,2.95)
    direction=Vector((0,0,1.23))-camera.location
    camera.rotation_euler=direction.to_track_quat('-Z','Y').to_euler()
    camera.data.type='ORTHO'
    camera.data.ortho_scale=2.78
    scene.camera=camera
    for name, location, power, size, color in (
        ("Key - warm pearl",(3,4,5),700,4.2,(1.0,.78,.53)),
        ("Fill - sea glass",(-4,2,2.8),460,4.0,(.30,.78,.78)),
        ("Rim - sunrise",(0,-3,4.5),900,3.0,(1.0,.57,.28)),
    ):
        data=bpy.data.lights.new(name,'AREA')
        obj=bpy.data.objects.new(name,data)
        bpy.context.collection.objects.link(obj)
        obj.location=location
        obj.data.energy=power
        obj.data.shape='DISK'
        obj.data.size=size
        obj.data.color=color
        obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=os.path.join(PREVIEW_DIR,"eshira-rigged-model-v01.png")
    scene.view_settings.view_transform='AgX'
    scene.frame_set(1)


def main():
    reset_scene()
    # Iteration should replace the source asset, not leave Blender .blend1 backups in Assets.
    bpy.context.preferences.filepaths.save_version = 0
    arm=build_character()
    setup_preview(arm)
    blend_path=os.path.join(SOURCE_DIR,"eshira-rigged-source-v01.blend")
    fbx_path=os.path.join(RESOURCE_DIR,"eshira-rigged-v01.fbx")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    bpy.ops.export_scene.fbx(
        filepath=fbx_path,
        use_selection=False,
        object_types={'ARMATURE','MESH'},
        apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z',
        axis_up='Y',
        add_leaf_bones=False,
        use_armature_deform_only=True,
        bake_anim=True,
        bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True,
        bake_anim_step=1.0,
        bake_anim_simplify_factor=1.0,
        path_mode='AUTO',
        embed_textures=False,
    )
    if os.environ.get("NACAR_SKIP_PORTRAIT") != "1":
        bpy.ops.render.render(write_still=True)
    print("ESHIRA_ASSET", blend_path, fbx_path, scene_counts())


def scene_counts():
    armatures=sum(1 for obj in bpy.context.scene.objects if obj.type=='ARMATURE')
    meshes=sum(1 for obj in bpy.context.scene.objects if obj.type=='MESH')
    clips=[action.name for action in bpy.data.actions]
    return {"armatures":armatures,"mesh_objects":meshes,"actions":clips}


if __name__ == "__main__":
    main()
