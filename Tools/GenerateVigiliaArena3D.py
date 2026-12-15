import bpy
import math
import os
import random
from mathutils import Vector


ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "Assets", "Art", "Environments", "Vigilia")
BLEND_PATH = os.path.join(OUT_DIR, "nacar-vigilia-arena-source-v01.blend")
FBX_PATH = os.path.join(OUT_DIR, "nacar-vigilia-arena-v01.fbx")
random.seed(2814)
os.makedirs(OUT_DIR, exist_ok=True)


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for datablocks in (bpy.data.meshes, bpy.data.curves):
        for datablock in list(datablocks):
            if datablock.users == 0:
                datablocks.remove(datablock)


def material(name, color, roughness=0.6, metallic=0.0, emission=0.0):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if emission > 0:
        bsdf.inputs["Emission Color"].default_value = (*color, 1.0)
        bsdf.inputs["Emission Strength"].default_value = emission
    return mat


MATS = {
    "Courtyard": material("Vigilia • courtyard pearlstone", (.78,.72,.68), .48, .12),
    "PearlStone": material("Vigilia • limestone pearl", (0.69, 0.65, 0.56), .42),
    "GlazedNacre": material("Vigilia • glazed nacre", (.42, .69, .67), .25, .18),
    "AgedBrass": material("Vigilia • weathered meridian brass", (.59, .37, .17), .3, .68),
    "SeaGlass": material("Vigilia • sea glass", (.18, .72, .66), .2, .12, .5),
    "SailCloth": material("Vigilia • wind-washed sailcloth", (.75, .73, .64), .78),
    "Basalt": material("Vigilia • island basalt", (.19, .25, .26), .9),
    "BasaltLight": material("Vigilia • exposed basalt", (.27, .32, .31), .84),
    "Cloudstone": material("Vigilia • cloudstone", (.64, .72, .73), .94),
    "CoralVine": material("Vigilia • saltvine", (.31, .49, .38), .86),
}


def finish(obj, name, mat, smooth=False):
    obj.name = name
    obj.data.materials.clear()
    obj.data.materials.append(MATS[mat])
    if obj.type == "MESH":
        for poly in obj.data.polygons:
            poly.use_smooth = smooth
    return obj


def uv_sphere(name, loc, scale, mat, segments=16, rings=10, smooth=True):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=1, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(obj, name, mat, smooth)


def cylinder(name, loc, radius, depth, mat, vertices=20, radius2=None):
    if radius2 is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=loc)
    else:
        bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius, radius2=radius2, depth=depth, location=loc)
    return finish(bpy.context.object, name, mat)


def cube(name, loc, scale, mat, bevel=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.object
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel > 0:
        mod = obj.modifiers.new("soft carved edges", "BEVEL")
        mod.width = bevel
        mod.segments = 2
        obj.modifiers.new("weighted corner normals", "WEIGHTED_NORMAL")
        bpy.ops.object.modifier_apply(modifier=mod.name)
        bpy.ops.object.modifier_apply(modifier="weighted corner normals")
    return finish(obj, name, mat)


def ellipse_disk(name, rx, ry, top_z, thickness, mat, segments=128, center_x=0.0, center_y=0.0):
    verts, faces = [], []
    rings = [(rx, ry, top_z), (rx, ry, top_z - thickness), (rx*.82, ry*.82, top_z-thickness-.28),
             (rx*.53, ry*.58, top_z-thickness-2.0), (rx*.27, ry*.32, top_z-thickness-5.4),
             (rx*.13, ry*.18, top_z-thickness-8.2), (rx*.04, ry*.07, top_z-thickness-10.0)]
    for ring_rx, ring_ry, z in rings:
        for i in range(segments):
            a = math.tau * i / segments
            wobble = 1.0 + .018*math.sin(a*7.0) + .012*math.sin(a*13.0+.4)
            verts.append((center_x+math.cos(a)*ring_rx*wobble, center_y+math.sin(a)*ring_ry*wobble, z))
    for r in range(len(rings)-1):
        for i in range(segments):
            a = r*segments+i
            b = r*segments+(i+1)%segments
            c = (r+1)*segments+(i+1)%segments
            d = (r+1)*segments+i
            faces.append((a,d,c,b))
    center_idx = len(verts)
    verts.append((center_x,center_y,rings[-1][2]-1.25))
    last = (len(rings)-1)*segments
    for i in range(segments):
        faces.append((last+i,last+(i+1)%segments,center_idx))
    mesh = bpy.data.meshes.new(name+" mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.materials.append(MATS[mat])
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    for p in mesh.polygons:
        p.use_smooth = True
    return obj


def ground_surface(name, rx, ry, z, mat, segments=128, radial=12):
    verts, faces = [], []
    for r in range(radial+1):
        t = r/radial
        for i in range(segments):
            a = math.tau*i/segments
            edge = 1 + .008*math.sin(a*9) + .005*math.cos(a*17)
            h = z + .018*math.sin(a*4+1.5)*t + .009*math.sin(t*24+a*6)
            verts.append((rx*t*edge*math.cos(a), ry*t*edge*math.sin(a), h))
    for r in range(radial):
        for i in range(segments):
            a=r*segments+i; b=r*segments+(i+1)%segments
            c=(r+1)*segments+(i+1)%segments; d=(r+1)*segments+i
            faces.append((a,d,c,b))
    mesh=bpy.data.meshes.new(name+" mesh"); mesh.from_pydata(verts, [], faces); mesh.materials.append(MATS[mat])
    mesh.update()
    uv_layer=mesh.uv_layers.new(name="Pearlstone scale")
    for poly in mesh.polygons:
        for loop_index in poly.loop_indices:
            v=mesh.vertices[mesh.loops[loop_index].vertex_index].co
            uv_layer.data[loop_index].uv=(v.x*.23+.5,v.y*.23+.5)
        poly.use_smooth=True
    obj=bpy.data.objects.new(name,mesh); bpy.context.collection.objects.link(obj)
    return obj


def torus(name, loc, major, minor, mat, scale=(1,1,1), major_segments=96, minor_segments=10):
    bpy.ops.mesh.primitive_torus_add(major_segments=major_segments, minor_segments=minor_segments,
                                     major_radius=major, minor_radius=minor, location=loc)
    obj=bpy.context.object
    obj.scale=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(obj,name,mat,True)


def arch(name, center_x, center_y, base_z, half_width, height, tube, mat, segments=40):
    sides=10; verts=[]; faces=[]
    for i in range(segments+1):
        a=math.pi*i/segments
        cx=center_x+math.cos(a)*half_width
        cz=base_z+math.sin(a)*height
        tangent=Vector((-math.sin(a)*half_width, math.cos(a)*height)).normalized()
        normal=Vector((tangent.y,-tangent.x))
        for j in range(sides):
            b=math.tau*j/sides
            x=cx+normal.x*math.cos(b)*tube
            z=cz+normal.y*math.cos(b)*tube
            y=center_y+math.sin(b)*tube*.78
            verts.append((x,y,z))
    for i in range(segments):
        for j in range(sides):
            a=i*sides+j; b=i*sides+(j+1)%sides; c=(i+1)*sides+(j+1)%sides; d=(i+1)*sides+j
            faces.append((a,b,c,d))
    mesh=bpy.data.meshes.new(name+" mesh"); mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS[mat]); mesh.update()
    obj=bpy.data.objects.new(name,mesh); bpy.context.collection.objects.link(obj)
    for p in mesh.polygons: p.use_smooth=True
    return obj


def curve_line(name, points, mat, bevel=.035, cyclic=False):
    curve=bpy.data.curves.new(name,"CURVE"); curve.dimensions="3D"; curve.resolution_u=12; curve.bevel_depth=bevel; curve.bevel_resolution=3
    spline=curve.splines.new("POLY"); spline.points.add(len(points)-1)
    for point,co in zip(spline.points,points): point.co=(co[0],co[1],co[2],1)
    spline.use_cyclic_u=cyclic
    obj=bpy.data.objects.new(name,curve); bpy.context.collection.objects.link(obj); obj.data.materials.append(MATS[mat])
    return obj


def make_lantern(x,y,scale=1.0):
    cylinder("Lantern • carved footing",(x,y,.48*scale),.82*scale,.9*scale,"PearlStone",24)
    cylinder("Lantern • brass plinth",(x,y,1.0*scale),.70*scale,.12*scale,"AgedBrass",24)
    cylinder("Lantern • fluted stem",(x,y,2.85*scale),.24*scale,3.7*scale,"AgedBrass",20,.12*scale)
    for z,r in ((1.2,.46),(1.45,.34),(4.55,.34),(4.82,.52),(5.08,.62)):
        torus("Lantern • meridian collar",(x,y,z*scale),r*scale,.065*scale,"AgedBrass")
    cylinder("Lantern • sea-glass heart",(x,y,5.60*scale),.42*scale,1.15*scale,"SeaGlass",12,.06*scale)
    cylinder("Lantern • crown",(x,y,6.25*scale),.64*scale,.18*scale,"AgedBrass",12,.22*scale)
    uv_sphere("Lantern • pearl finial",(x,y,6.52*scale),(.20*scale,)*3,"GlazedNacre",12,8)
    for i in range(8):
        a=math.tau*i/8
        px=x+math.cos(a)*.55*scale; py=y+math.sin(a)*.55*scale
        cylinder("Lantern • glass cage rib",(px,py,5.55*scale),.045*scale,1.18*scale,"AgedBrass",8)


def floating_island(x,y,z,rx,ry,height):
    verts=[]; faces=[]; segments=48
    rings=[(1.0,z),(0.86,z-height*.20),(0.66,z-height*.48),(0.39,z-height*.78),(0.12,z-height)]
    for ring_index,(factor,ring_z) in enumerate(rings):
        for i in range(segments):
            a=math.tau*i/segments
            wobble=1+.08*math.sin(a*5+ring_index*.7)+.035*math.cos(a*9)
            verts.append((x+math.cos(a)*rx*factor*wobble,y+math.sin(a)*ry*factor*wobble,ring_z))
    for ring in range(len(rings)-1):
        for i in range(segments):
            a=ring*segments+i; b=ring*segments+(i+1)%segments
            c=(ring+1)*segments+(i+1)%segments; d=(ring+1)*segments+i
            faces.append((a,d,c,b))
    tip=len(verts); verts.append((x,y,z-height*1.08))
    last=(len(rings)-1)*segments
    for i in range(segments): faces.append((last+i,tip,last+(i+1)%segments))
    mesh=bpy.data.meshes.new("Floating basalt island mesh"); mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS["Basalt"]); mesh.update()
    island=bpy.data.objects.new("Distant floating island • basalt root",mesh); bpy.context.collection.objects.link(island)
    for poly in mesh.polygons: poly.use_smooth=True
    # A pale, organic cap and saltgrass make the island read as inhabited land.
    uv_sphere("Distant floating island • grass crown",(x,y,z+.30),(rx*.86,ry*.86,.32),"CoralVine",24,12)
    for i in range(5):
        a=math.tau*i/5+random.random()*.3
        px=x+math.cos(a)*rx*.52; py=y+math.sin(a)*ry*.52
        tall=random.uniform(1.4,3.2)
        cylinder("Distant floating island • pearl spire",(px,py,z+.3+tall*.5),.48,tall,"PearlStone",7,.03)
    # Suspended nacre shards create distinctive silhouettes under each isle.
    for i in range(4):
        a=math.tau*i/4+.2
        px=x+math.cos(a)*rx*.38; py=y+math.sin(a)*ry*.38
        cylinder("Distant floating island • hanging sea-glass",(px,py,z-height*.65),.18,1.0,"SeaGlass",7,.015)


def banner(x,y,z,width,height,lean=0):
    verts=[]; faces=[]; nx=8; nz=8
    for j in range(nz+1):
        v=j/nz
        for i in range(nx+1):
            u=i/nx
            px=x+(u-.5)*width + lean*v*v
            # Give the cloth real depth and a softer, wind-pulled silhouette;
            # a perfectly flat sail reads like a UI panel from the battle camera.
            py=y + .72*math.sin(u*math.pi*2+v*1.5)*v
            pz=z-v*height
            if j==nz:
                pz-=.34*abs(math.sin(u*math.pi*2))
            verts.append((px,py,pz))
    for j in range(nz):
        for i in range(nx):
            a=j*(nx+1)+i; faces.append((a,a+1,a+nx+2,a+nx+1))
    mesh=bpy.data.meshes.new("Vigilia sailcloth mesh"); mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS["SailCloth"]); mesh.update()
    obj=bpy.data.objects.new("Sail banner • sculpted in the wind",mesh); bpy.context.collection.objects.link(obj)
    for p in mesh.polygons: p.use_smooth=True
    curve_line("Banner • stitched edge",[(x-width*.48,y,z),(x+width*.48,y,z)],"AgedBrass",.035)
    return obj


def build_arena():
    # A circular, open-air terrace: its silhouette and layered underside make
    # the fighting ground part of a floating architectural environment.
    ellipse_disk("Terrace • suspended basalt body",17.9,26.2,.0,1.2,"Basalt",144)
    ellipse_disk("Terrace • nacre belt",17.4,25.7,-.02,.24,"AgedBrass",144)
    ellipse_disk("Terrace • pale carved fascia",17.18,25.45,.02,.40,"PearlStone",144)
    ground_surface("Continuous pearlstone courtyard",16.75,24.95,.035,"Courtyard",144,18)

    # Central compass ring and delicate inlaid routes keep the arena ceremonial
    # without dividing it into a board or a square combat grid.
    torus("Floor inlay • outer meridian",(0,0,.065),7.45,.055,"AgedBrass",(1,1.43,1))
    torus("Floor inlay • inner meridian",(0,0,.070),6.82,.035,"GlazedNacre",(1,1.43,1))
    torus("Floor inlay • outer court",(0,0,.060),14.9,.045,"AgedBrass",(1,1.49,1))
    torus("Floor inlay • inner court",(0,0,.062),14.42,.030,"GlazedNacre",(1,1.49,1))
    for i in range(8):
        a=math.tau*i/8
        start=7.5; end=14.35
        curve_line("Floor inlay • radial current",[(math.cos(a)*start,math.sin(a)*start*1.43,.065),
                                                    (math.cos(a)*end,math.sin(a)*end*1.49,.065)],"AgedBrass",.027)
        px=math.cos(a)*14.0; py=math.sin(a)*14.0*1.49
        uv_sphere("Compass point • sea-glass pearl",(px,py,.12),(.16,.20,.08),"SeaGlass",12,8)
    for i in range(4):
        a=math.tau*i/4+math.pi/4
        px=math.cos(a)*6.15; py=math.sin(a)*6.15*1.43
        petal=uv_sphere("Compass rose • nacre petal",(px,py,.105),(.24,.72,.06),"AgedBrass",12,8)
        petal.rotation_euler[2]=a

    # Low retaining parapets follow the far ellipse; the entrance gaps stay
    # clear so the camera can read the teams and the advancing waves.
    for i in range(22):
        a=math.radians(28+i*5.6)
        x=16.75*math.cos(a); y=24.5*math.sin(a)
        if abs(x)<4.9 and y>20: continue
        cylinder("Far balustrade • pearl pier",(x,y,.58),.30,1.16,"PearlStone",12)
        cylinder("Far balustrade • brass cap",(x,y,1.19),.38,.13,"AgedBrass",12)
        uv_sphere("Far balustrade • sea-glass finial",(x,y,1.48),(.16,.16,.25),"SeaGlass",10,8)
    curve_line("Far balustrade • nacre rail",[(16.55*math.cos(math.radians(28+i*5.6)),24.3*math.sin(math.radians(28+i*5.6)),.98) for i in range(23)],"PearlStone",.16)
    curve_line("Far balustrade • brass edge",[(16.55*math.cos(math.radians(28+i*5.6)),24.3*math.sin(math.radians(28+i*5.6)),1.16) for i in range(23)],"AgedBrass",.045)

    # Curved arcades and beacon towers form strong 3D silhouettes along the
    # sides and at the far end; none is a camera-facing backdrop card.
    for x,y,w,h in ((0,24.0,7.5,7.5),(-10.4,18.0,3.2,4.6),(10.4,18.0,3.2,4.6)):
        arch("Vigilia • sculpted nacre arcade",x,y,.12,w,h,.36,"PearlStone",52)
        arch("Vigilia • brass meridian ribs",x,y-.16,.14,w*.84,h*.84,.10,"AgedBrass",48)
        for side in (-1,1):
            px=x+side*w
            cylinder("Arcade • carved foot",(px,y,.66),.66,1.25,"PearlStone",18)
            cylinder("Arcade • brass foot ring",(px,y,1.10),.73,.14,"AgedBrass",18)
            uv_sphere("Arcade • sea-glass keystone",(x+side*w*.70,y-.40,h*.78),(.28,.18,.38),"SeaGlass",12,8)

    for x in (-12.0,12.0):
        make_lantern(x,1.0,.90)
        # Tall mast and billowing sail add scale and an original silhouette.
        cylinder("Sail mast • brass spar",(x*.77,3.5,3.35),.13,6.7,"AgedBrass",16)
        cylinder("Sail mast • crossbeam",(x*.77,3.5,6.20),.10,4.8,"AgedBrass",16)
        banner(x*.77,3.42,6.05,4.2,4.1,lean=.68*math.copysign(1,x))
        for y in (-13.0,-5.0,5.0,13.0):
            px=x*.92
            cylinder("Terrace border • weathered column",(px,y,1.45),.38,2.9,"PearlStone",16,.30)
            torus("Terrace border • brass collar",(px,y,.58),.48,.09,"AgedBrass")
            torus("Terrace border • pearl capital",(px,y,2.85),.54,.11,"GlazedNacre")
            uv_sphere("Terrace border • lantern pearl",(px,y,3.32),(.22,.22,.36),"SeaGlass",12,8)

    # The open horizon is populated with actual geometry: suspended islands,
    # salt waterfalls and cloudstone masses, never a 2D panorama plane.
    floating_island(-14,49,8.0,4.1,4.8,5.8)
    floating_island(-31,42,6.5,3.2,4.0,4.5)
    floating_island(19,52,8.0,3.8,4.8,5.2)
    floating_island(-4,65,10.0,2.8,3.5,4.2)
    floating_island(33,64,11.0,3.0,3.7,4.6)
    # The cloud sea is supplied by the regional skybox; the floating islands
    # remain physical geometry with parallax as the party advances.

    # Small saltvine growths root into the side parapets, providing organic
    # color accents without obscuring the central combat lane.
    for side in (-1,1):
        for j in range(5):
            x=side*(14.7+random.uniform(-.35,.35)); y=-9+j*4.4
            for leaf in range(3):
                a=math.tau*leaf/3+j*.45
                lx=x+math.cos(a)*.38; ly=y+math.sin(a)*.38
                uv_sphere("Saltvine • shell leaf",(lx,ly,.32+leaf*.07),(.14,.38,.08),"CoralVine",10,6)


def merge_by_material():
    bpy.ops.object.select_all(action="DESELECT")
    for name, mat in MATS.items():
        objs=[obj for obj in bpy.context.scene.objects if obj.type=="MESH" and any(slot==mat for slot in obj.data.materials)]
        if not objs:
            continue
        bpy.ops.object.select_all(action="DESELECT")
        for obj in objs: obj.select_set(True)
        bpy.context.view_layer.objects.active=objs[0]
        bpy.ops.object.join()
        obj=bpy.context.object
        obj.name="VigiliaArena_"+name
        obj.data.name="VigiliaArenaMesh_"+name
        # The FBX carries clean material names for Unity to remap to project
        # materials with mobile-friendly shader settings.
        obj.data.materials.clear(); obj.data.materials.append(mat)
        obj.select_set(False)


clear_scene()
build_arena()
merge_by_material()

scene=bpy.context.scene
scene.render.resolution_x=1440
scene.render.resolution_y=810
scene.render.resolution_percentage=100
scene.world.color=(.15,.23,.27)
scene.render.image_settings.file_format="PNG"

# Save a fully editable native source, then export only the environment meshes.
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=BLEND_PATH)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.export_scene.fbx(filepath=FBX_PATH, use_selection=True, object_types={"MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                         use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False,
                         path_mode="AUTO", use_custom_props=False)

print("NACAR_VIGILIA_ARENA_SOURCE="+BLEND_PATH)
print("NACAR_VIGILIA_ARENA_FBX="+FBX_PATH)
print("NACAR_VIGILIA_ARENA_MATERIAL_GROUPS="+str(len(MATS)))
print("NACAR_VIGILIA_ARENA_OBJECTS="+str(len([obj for obj in bpy.context.scene.objects if obj.type=="MESH"])))
