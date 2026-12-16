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
    "CourtyardWarm": material("Vigilia • courtyard pearlstone warm", (.78,.72,.64), .50, .10),
    "CourtyardCool": material("Vigilia • courtyard pearlstone cool", (.68,.73,.78), .50, .10),
    "CourtyardRose": material("Vigilia • courtyard pearlstone rose", (.78,.68,.68), .50, .10),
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


def carved_arcade(x, y, width, height):
    # Individual voussoirs give the arch a stone face and a deep soffit.
    for i in range(19):
        a0=math.pi*(i+.025)/19
        a1=math.pi*(i+.975)/19
        verts=[]
        for depth in (-.40,.40):
            for radius in (0,1):
                for a in (a0,a1):
                    verts.append((x+math.cos(a)*(width+radius*.48),y+depth,
                                  .12+math.sin(a)*(height+radius*.48)))
        faces=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
        mesh=bpy.data.meshes.new("Carved arcade block")
        mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS["PearlStone"]); mesh.update()
        obj=bpy.data.objects.new("Arcade • cut pearlstone voussoir",mesh)
        bpy.context.collection.objects.link(obj)
        # Project stone grain in world units before beveling, so the new
        # chamfers inherit UVs and the voussoirs receive the limestone map.
        uv=mesh.uv_layers.new(name="Carved stone")
        for poly in mesh.polygons:
            axis=max(range(3),key=lambda k:abs(poly.normal[k]))
            axes=[k for k in range(3) if k!=axis]
            for loop in poly.loop_indices:
                co=mesh.vertices[mesh.loops[loop].vertex_index].co
                uv.data[loop].uv=(co[axes[0]]*.42,co[axes[1]]*.42)
        bevel=obj.modifiers.new("Worn stone arris","BEVEL")
        bevel.width=.045
        bevel.segments=3
        bpy.context.view_layer.objects.active=obj
        obj.select_set(True)
        bpy.ops.object.modifier_apply(modifier=bevel.name)
        obj.select_set(False)
    for side in (-1,1):
        px=x+side*(width+.22)
        cube("Arcade • foundation",(px,y,.19),(1.45,1.30,.32),"PearlStone",.08)
        cube("Arcade • foot moulding",(px,y,.40),(1.22,1.12,.13),"AgedBrass",.04)
        # Recessed glazed plaques face the encounter lane.
        cube("Arcade • inset enamel",(px,y-.46,.83),(.34,.12,.48),"GlazedNacre",.04)
    uv_sphere("Arcade • crown pearl",(x,y-.48,height+.42),(.24,.15,.30),"SeaGlass",16,10)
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
    # Broad weathered shoulders taper into uneven basalt strata.
    rings=[(1.0,z),(1.02,z-height*.07),(.89,z-height*.20),(.78,z-height*.34),
           (.66,z-height*.48),(.50,z-height*.63),(.34,z-height*.78),(.12,z-height)]
    for ring_index,(factor,ring_z) in enumerate(rings):
        for i in range(segments):
            a=math.tau*i/segments
            wobble=1+.11*math.sin(a*5+ring_index*.7)+.055*math.cos(a*9+ring_index*.4)
            dz=height*.045*math.sin(a*7+ring_index*.8) if ring_index else 0
            verts.append((x+math.cos(a)*rx*factor*wobble,y+math.sin(a)*ry*factor*wobble,ring_z+dz))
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
    for poly in mesh.polygons: poly.use_smooth=False
    # Connect the crown to the actual rim with a sloping mesh.
    crown_verts=[]; crown_faces=[]
    for ring in range(5):
        t=ring/4
        for i in range(segments):
            a=math.tau*i/segments
            wobble=1+.11*math.sin(a*5)+.055*math.cos(a*9)
            crown_verts.append((x+math.cos(a)*rx*t*wobble,y+math.sin(a)*ry*t*wobble,
                                z+.42*(1-t*t)+.10*math.sin(a*5)*t*(1-t)))
    for ring in range(4):
        for i in range(segments):
            a=ring*segments+i; b=ring*segments+(i+1)%segments
            crown_faces.append((a,a+segments,b+segments,b))
    crown_mesh=bpy.data.meshes.new("Saltgrass crown")
    crown_mesh.from_pydata(crown_verts,[],crown_faces); crown_mesh.materials.append(MATS["CoralVine"]); crown_mesh.update()
    crown=bpy.data.objects.new("Distant floating island • saltgrass crown",crown_mesh)
    bpy.context.collection.objects.link(crown)
    for poly in crown_mesh.polygons: poly.use_smooth=True
    cylinder("Distant floating island • observatory footing",(x,y,z+.50),rx*.22,.24,"PearlStone",16)
    cylinder("Distant floating island • observatory drum",(x,y,z+1.15),rx*.16,1.1,"PearlStone",16)
    cylinder("Distant floating island • observatory roof",(x,y,z+1.90),rx*.20,.65,"GlazedNacre",16,.04)
    torus("Distant floating island • roof rim",(x,y,z+1.62),rx*.18,.065,"AgedBrass",major_segments=32)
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
    back=len(verts)
    verts.extend((x,y+.018,z) for x,y,z in list(verts))
    for j in range(nz):
        for i in range(nx):
            a=j*(nx+1)+i; face=(a,a+1,a+nx+2,a+nx+1)
            faces.append(face)
            # Unity Standard culls back faces. Give the cloth a visible reverse.
            faces.append(tuple(back+index for index in reversed(face)))
    boundary=list(range(nx+1))+[j*(nx+1)+nx for j in range(1,nz+1)]
    boundary += [nz*(nx+1)+i for i in range(nx-1,-1,-1)]
    boundary += [j*(nx+1) for j in range(nz-1,0,-1)]
    for i,a in enumerate(boundary):
        b=boundary[(i+1)%len(boundary)]
        faces.append((a,back+a,back+b,b))
    mesh=bpy.data.meshes.new("Vigilia sailcloth mesh"); mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS["SailCloth"]); mesh.update()
    obj=bpy.data.objects.new("Sail banner • sculpted in the wind",mesh); bpy.context.collection.objects.link(obj)
    for p in mesh.polygons: p.use_smooth=True
    curve_line("Banner • stitched edge",[(x-width*.48,y,z),(x+width*.48,y,z)],"AgedBrass",.035)
    # Sewn borders follow the same wind deformation on each face.
    for offset in (-.025,.045):
        for u in (.08,.92):
            points=[]
            for j in range(nz+1):
                v=j/nz
                points.append((x+(u-.5)*width+lean*v*v,
                    y+.72*math.sin(u*math.pi*2+v*1.5)*v+offset,z-v*height))
            curve_line("Banner • woven border",points,"GlazedNacre",.035)
        # The cartographers' compass is embroidered on both faces. Sample
        # the same displaced cloth surface so the motif follows the folds.
        def embroider(u,v):
            return (x+(u-.5)*width+lean*v*v,
                    y+.72*math.sin(u*math.pi*2+v*1.5)*v+offset,
                    z-v*height)
        for radius in (.145,.17):
            curve_line("Banner • compass ring",
                [embroider(.5+radius*math.cos(math.tau*i/48),
                           .43+radius*width/height*math.sin(math.tau*i/48))
                 for i in range(48)],"AgedBrass",.025,True)
        for i in range(8):
            a=math.tau*i/8
            r=.23 if i%2==0 else .115
            curve_line("Banner • compass embroidery",
                [embroider(.5+t*math.cos(a),.43+t*width/height*math.sin(a))
                 for t in (.018,r*.5,r)],"AgedBrass",.035)
        for v in (.82,.86):
            curve_line("Banner • hem embroidery",
                [embroider(.10+.80*i/32,v) for i in range(33)],"GlazedNacre",.025)
    return obj


def causeway():
    # Continuous walkable terrace with layered, irregular basalt edges.
    rows=[]
    for i in range(121):
        y=-38+i
        center=.8*math.sin(y*.10)
        left=17.8+1.7*math.sin(y*.23+.5)+.65*math.sin(y*.71)
        right=18.2+1.9*math.sin(y*.19+1.7)+.7*math.cos(y*.63)
        rows.append((y,center-left,center+right))
    verts=[]; faces=[]
    for y,left,right in rows:
        for j in range(9):
            verts.append((left+(right-left)*j/8,y,.035))
    for i in range(len(rows)-1):
        for j in range(8):
            a=i*9+j
            faces.append((a,a+1,a+10,a+9))
    mesh=bpy.data.meshes.new("Terrace paving mesh")
    mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS["Courtyard"]); mesh.update()
    uv=mesh.uv_layers.new(name="Pearlstone scale")
    for poly in mesh.polygons:
        for index in poly.loop_indices:
            v=mesh.vertices[mesh.loops[index].vertex_index].co
            uv.data[index].uv=(v.x*.23+.5,v.y*.23+.5)
    obj=bpy.data.objects.new("Terrace • continuous pearlstone paving",mesh)
    bpy.context.collection.objects.link(obj)
    cut_paving()
    # Inlaid meridian borders frame the combat lane. Keep the middle clear
    # for feet and targeting indicators; the paired waves follow the route.
    for side in (-1,1):
        for offset in (0,.18):
            points=[]
            for i in range(593):
                y=-37+i*.20
                x=side*(5.8+offset+.34*math.sin(y*math.tau/8))
                points.append((x,y,.071))
            curve_line("Terrace • engraved meridian ribbon",points,"AgedBrass",.025)
        # Small enamel lozenges between the border and the parapet.
        for i in range(59):
            y=-35+i*2
            x=side*(6.55+.34*math.sin(y*math.tau/8))
            z=.071
            verts=[(x-.14,y,z),(x,y-.32,z),(x+.14,y,z),(x,y+.32,z)]
            mesh=bpy.data.meshes.new("Meridian enamel tessera")
            mesh.from_pydata(verts,[],[(0,1,2,3)])
            mesh.materials.append(MATS["GlazedNacre"]); mesh.update()
            obj=bpy.data.objects.new("Terrace • enamel tessera",mesh)
            bpy.context.collection.objects.link(obj)
            curve_line("Terrace • tessera brass setting",verts,"AgedBrass",.016,True)
    for side in (-1,1):
        verts=[]
        levels=((0,.034),(.15,-.24),(.22,-.58),(.65,-1.0),(1.3,-2.0),(3.5,-4.2),(6,-6.8))
        for y,left,right in rows:
            edge=left if side<0 else right
            for level,(inset,z) in enumerate(levels):
                rough=0 if level<3 else .45*math.sin(y*.8+level*2)
                verts.append((edge-side*(inset+rough),y,z+(0 if level<3 else .35*math.sin(y*.49+level))))
        for band,key in enumerate(("PearlStone","AgedBrass","BasaltLight","BasaltLight","Basalt","Basalt")):
            faces=[]
            for i in range(len(rows)-1):
                a=i*7+band
                faces.append((a,a+7,a+8,a+1) if side<0 else (a+1,a+8,a+7,a))
            mesh=bpy.data.meshes.new("Layered terrace edge")
            mesh.from_pydata(verts,[],faces); mesh.materials.append(MATS[key]); mesh.update()
            obj=bpy.data.objects.new("Terrace • layered basalt edge",mesh)
            bpy.context.collection.objects.link(obj)
    for side in (-1,1):
        for start in range(-34,76,10):
            points=[]
            for j in range(13):
                y=start+j*.62
                x=side*(11.8+.65*math.sin(y*.16))+.8*math.sin(y*.10)
                points.append((x,y,.063))
            curve_line("Terrace • drainage inlay",points,"AgedBrass",.035)


def cut_paving():
    # Build individually beveled flagstones from jittered Voronoi cells.
    # The continuous terrace and recessed mortar bed remain beneath them.
    rng=random.Random(9071)
    min_x,max_x=-15.8,15.8
    min_y,max_y=-37.0,81.0
    columns,rows=18,68
    cell_width=(max_x-min_x)/columns
    cell_depth=(max_y-min_y)/rows
    sites=[]
    for row in range(rows):
        for column in range(columns):
            x=min_x+cell_width*(column+.5)+rng.uniform(-cell_width*.30,cell_width*.30)
            y=min_y+cell_depth*(row+.5)+rng.uniform(-cell_depth*.30,cell_depth*.30)
            sites.append(Vector((x,y)))

    def clip_cell(polygon,normal,limit):
        clipped=[]
        if not polygon: return clipped
        previous=polygon[-1]
        previous_distance=normal.dot(previous)-limit
        for current in polygon:
            current_distance=normal.dot(current)-limit
            previous_inside=previous_distance<=0.0
            current_inside=current_distance<=0.0
            if previous_inside!=current_inside:
                denominator=previous_distance-current_distance
                amount=previous_distance/denominator if abs(denominator)>1e-8 else 0.0
                clipped.append(previous.lerp(current,amount))
            if current_inside: clipped.append(current)
            previous=current
            previous_distance=current_distance
        return clipped

    # A dark bed makes the varied joints read as recessed mortar.
    bed=bpy.data.meshes.new("Pearlstone mortar bed")
    bed.from_pydata([(min_x,min_y,.047),(max_x,min_y,.047),(max_x,max_y,.047),(min_x,max_y,.047)],[],[(0,1,2,3)])
    bed.materials.append(MATS["Basalt"]); bed.update()
    bed_obj=bpy.data.objects.new("Terrace • recessed mortar",bed)
    bpy.context.collection.objects.link(bed_obj)

    stone_keys=("Courtyard","CourtyardWarm","CourtyardCool","CourtyardRose")
    stone_weights=(.62,.19,.13,.06)
    stone_meshes={key:{"verts":[],"faces":[]} for key in stone_keys}
    for site_index,site in enumerate(sites):
        row=site_index//columns
        column=site_index%columns
        polygon=[Vector((min_x,min_y)),Vector((max_x,min_y)),
                 Vector((max_x,max_y)),Vector((min_x,max_y))]
        for other_row in range(max(0,row-1),min(rows-1,row+1)+1):
            for other_column in range(max(0,column-1),min(columns-1,column+1)+1):
                other_index=other_row*columns+other_column
                if other_index==site_index: continue
                other=sites[other_index]
                normal=2.0*(other-site)
                limit=other.dot(other)-site.dot(site)
                polygon=clip_cell(polygon,normal,limit)
                if len(polygon)<3: break
            if len(polygon)<3: break
        if len(polygon)<3: continue

        center=sum(polygon,Vector((0,0)))/len(polygon)
        inset=rng.uniform(.990,.995)
        outline=[center+(point-center)*inset for point in polygon]
        top_y=.055+rng.uniform(-.001,.001)
        key=rng.choices(stone_keys,weights=stone_weights,k=1)[0]
        bucket=stone_meshes[key]
        verts=bucket["verts"]; faces=bucket["faces"]
        first=len(verts)
        for point in outline: verts.append((point.x,point.y,.047))
        for point in outline:
            inner=center+(point-center)*.996
            verts.append((inner.x,inner.y,top_y))
        count=len(outline)
        for i in range(count):
            j=(i+1)%count
            faces.append((first+i,first+j,first+count+j,first+count+i))
        faces.append(tuple(first+count+i for i in range(count)))

    for key,bucket in stone_meshes.items():
        if not bucket["faces"]: continue
        mesh=bpy.data.meshes.new("Jittered Voronoi pearlstone flags • "+key)
        mesh.from_pydata(bucket["verts"],[],bucket["faces"]); mesh.materials.append(MATS[key]); mesh.update()
        uv=mesh.uv_layers.new(name="Continuous pearlstone mineral grain")
        for loop in mesh.loops:
            point=mesh.vertices[loop.vertex_index].co
            uv.data[loop.index].uv=(point.x*.23+.5,point.y*.23+.5)
        obj=bpy.data.objects.new("Terrace • irregular pearlstone flagstones • "+key,mesh)
        bpy.context.collection.objects.link(obj)


def build_arena():
    causeway()
    # Paired beacons between encounters give the walk a visible landmark.
    # The central lane stays open for the party and its camera.
    for y in (7.2,21.6):
        for side in (-1,1):
            x=side*10.5
            cylinder("Route beacon • limestone base",(x,y,.18),.84,.30,"PearlStone",12)
            cylinder("Route beacon • brass plinth",(x,y,.39),.65,.14,"AgedBrass",12)
            cylinder("Route beacon • tapered shaft",(x,y,1.43),.47,1.95,"GlazedNacre",8,.28)
            torus("Route beacon • upper collar",(x,y,2.37),.34,.075,"AgedBrass",major_segments=24)
            cylinder("Route beacon • crown",(x,y,2.56),.39,.22,"PearlStone",8,.23)
            uv_sphere("Route beacon • luminous pearl",(x,y,2.91),(.23,.23,.34),"SeaGlass",16,10)
            for angle in range(4):
                a=math.tau*angle/4
                curve_line("Route beacon • brass rib",[
                    (x+.47*math.cos(a),y+.47*math.sin(a),.52),
                    (x+.39*math.cos(a),y+.39*math.sin(a),1.45),
                    (x+.29*math.cos(a),y+.29*math.sin(a),2.34)],"AgedBrass",.035)
    for side in (-1,1):
        for start in (-30,-17,-4,9,22,35):
            points=[]
            for i in range(5):
                y=start+i*2.2
                x=side*(15.1+.5*math.sin(y*.16))+.8*math.sin(y*.10)
                cylinder("Balustrade • pearl pier",(x,y,.58),.27,1.16,"PearlStone",12)
                cylinder("Balustrade • brass cap",(x,y,1.19),.35,.13,"AgedBrass",12)
                uv_sphere("Balustrade • sea-glass finial",(x,y,1.45),(.14,.14,.22),"SeaGlass",10,8)
                points.append((x,y,.97))
            curve_line("Balustrade • nacre rail",points,"PearlStone",.12)

    # Small porticoes along the route establish scale without crossing the
    # combat lane. Each has a recessed door, stepped plinth and carved lintel.
    for side,y in ((-1,8),(1,19),(-1,32),(1,48),(-1,64)):
        x=side*14.0
        for step in range(3):
            cube("Portico • stone step",(x,y,.10+step*.13),(3.0-step*.22,4.2-step*.22,.20),"PearlStone",.06)
        for dy in (-1.45,1.45):
            cylinder("Portico • column",(x,y+dy,2.4),.28,4.0,"PearlStone",16,.22)
            cylinder("Portico • capital",(x,y+dy,4.36),.40,.22,"AgedBrass",16)
            torus("Portico • collar",(x,y+dy,1.02),.32,.07,"GlazedNacre",major_segments=24)
            # Spiral incisions and collar rings follow each column's taper.
            for z in (.62,.80,3.96,4.12):
                torus("Portico • engraved collar",(x,y+dy,z),.28,.028,"AgedBrass",
                      major_segments=24,minor_segments=6)
            for flute in range(6):
                points=[]
                for k in range(33):
                    t=k/32
                    angle=math.tau*(flute/6+t*.32)
                    radius=.274-.055*t
                    points.append((x+radius*math.cos(angle),y+dy+radius*math.sin(angle),1.10+2.78*t))
                curve_line("Portico • spiral fluting",points,"GlazedNacre",.018)
        cube("Portico • lintel",(x,y,4.62),(.86,3.8,.44),"PearlStone",.10)
        cube("Portico • brass cornice",(x,y,4.89),(1.0,4.0,.13),"AgedBrass",.04)
        uv_sphere("Portico • nacre crest",(x,y,5.15),(.34,.50,.36),"SeaGlass",16,10)
        # Recessed enamel doors face the route. Each doorway has a carved
        # surround, a split leaf and brass fittings at hand height.
        face=x-side*.36
        cube("Portico • recessed stone surround",(face,y,2.30),(.32,2.65,3.75),"PearlStone",.10)
        for leaf in (-1,1):
            py=y+leaf*.57
            cube("Portico • enamel door leaf",(face-side*.19,py,2.18),(.12,1.10,3.36),"GlazedNacre",.06)
            for z in (1.02,3.32):
                cube("Portico • door strap",(face-side*.27,py,z),(.08,.91,.10),"AgedBrass",.025)
            # Recessed enamel panels framed with fine brass mouldings.
            for z in (1.58,2.72):
                cube("Portico • raised panel",(face-side*.27,py,z),(.08,.79,.82),"PearlStone",.05)
                cube("Portico • inset panel",(face-side*.32,py,z),(.07,.66,.68),"GlazedNacre",.045)
                for sign in (-1,1):
                    curve_line("Portico • panel diagonal",
                        [(face-side*.365,py-.25,z-sign*.25),
                         (face-side*.365,py+.25,z+sign*.25)],"AgedBrass",.018)
                uv_sphere("Portico • panel boss",(face-side*.38,py,z),(.055,.09,.09),"AgedBrass",12,8)
            uv_sphere("Portico • door handle",(face-side*.33,y+leaf*.20,2.10),(.11,.12,.14),"AgedBrass",12,8)
        for dy in (-1.38,1.38):
            cube("Portico • carved jamb",(face-side*.18,y+dy,2.28),(.30,.24,3.90),"PearlStone",.06)
            for z in (.62,3.92):
                cube("Portico • jamb collar",(face-side*.19,y+dy,z),(.34,.33,.15),"AgedBrass",.035)
        # A shallow arch follows the doorway in the Y/Z plane.
        points=[]
        for i in range(33):
            a=math.pi*i/32
            points.append((face-side*.24,y+1.37*math.cos(a),3.85+.64*math.sin(a)))
        curve_line("Portico • arched enamel moulding",points,"AgedBrass",.075)
        # Carved radial relief on the lintel, facing the route. Batch the
        # repeated relief facets into one mesh per doorway for export.
        vertices=[]; faces=[]
        front=face-side*.46
        def facet(coords):
            start=len(vertices)
            vertices.extend((front-side*depth,y+dy,z) for dy,z,depth in coords)
            faces.append(tuple(range(start,start+len(coords))))
        for k in range(9):
            cy=-1.20+k*.30
            h=.10 if k%2 else .16
            facet([(cy-.10,4.58,0),(cy,4.58+h,.025),
                   (cy+.10,4.58,0),(cy,4.58-h,.025)])
        mesh=bpy.data.meshes.new("Portico relief")
        mesh.from_pydata(vertices,[],faces)
        mesh.materials.append(MATS["GlazedNacre"]); mesh.update()
        relief=bpy.data.objects.new("Portico • carved nacre lintel relief",mesh)
        bpy.context.collection.objects.link(relief)

    # Sparse compass medallions mark encounter stops, leaving the central
    # surface uninterrupted between them.
    # Unity places the imported model at half scale, with Blender Y along
    # the positive route axis. Match the three campaign encounter offsets.
    for y in (0,14.4,28.8):
        for radius in (2.8,3.05):
            points=[(radius*math.cos(math.tau*i/80),y+radius*math.sin(math.tau*i/80),.059) for i in range(80)]
            curve_line("Waymark • brass inlay",points,"AgedBrass",.018,True)
        for i in range(8):
            a=math.tau*i/8
            uv_sphere("Waymark • glass stud",(3.17*math.cos(a),y+3.17*math.sin(a),.065),(.075,.075,.035),"GlazedNacre",10,6)

    # Curved arcades and beacon towers form strong 3D silhouettes along the
    # sides and at the far end; none is a camera-facing backdrop card.
    for x,y,w,h in ((0,42.0,7.5,7.5),(-10.4,18.0,3.2,4.6),(10.4,27.0,3.2,4.6),
                    (0,72.0,6.8,6.4)):
        carved_arcade(x,y,w,h)
        arch("Vigilia • brass meridian ribs",x,y-.16,.14,w*.84,h*.84,.10,"AgedBrass",48)
        for side in (-1,1):
            px=x+side*w
            cylinder("Arcade • carved foot",(px,y,.66),.66,1.25,"PearlStone",18)
            cylinder("Arcade • brass foot ring",(px,y,1.10),.73,.14,"AgedBrass",18)
            uv_sphere("Arcade • sea-glass keystone",(x+side*w*.70,y-.40,h*.78),(.28,.18,.38),"SeaGlass",12,8)

    for x in (-12.8,12.8):
        for y in (-22.0,-6.0,10.0,30.0,50.0,68.0):
            make_lantern(x,y,.78)
        # Tall mast and billowing sail add scale and an original silhouette.
        mast_x=x*1.12
        mast_y=16.0 if x<0 else 22.0
        cylinder("Sail mast • brass spar",(mast_x,mast_y,3.35),.13,6.7,"AgedBrass",16)
        beam=cylinder("Sail mast • crossbeam",(mast_x,mast_y,6.20),.10,4.8,"AgedBrass",16)
        beam.rotation_euler[1]=math.pi/2
        banner(mast_x,mast_y-.08,6.05,4.2,4.1,lean=.68*math.copysign(1,x))
        for y in (-13.0,-5.0,5.0,13.0):
            px=x*.92
            cylinder("Terrace border • weathered column",(px,y,1.45),.38,2.9,"PearlStone",16,.30)
            torus("Terrace border • brass collar",(px,y,.58),.48,.09,"AgedBrass")
            torus("Terrace border • pearl capital",(px,y,2.85),.54,.11,"GlazedNacre")
            uv_sphere("Terrace border • lantern pearl",(px,y,3.32),(.22,.22,.36),"SeaGlass",12,8)
            # Narrow enamel flutes and brass collars break up the shafts.
            for flute in range(8):
                a=math.tau*flute/8
                fx=px+.345*math.cos(a); fy=y+.345*math.sin(a)
                cylinder("Terrace border • enamel flute",(fx,fy,1.72),.035,1.65,"GlazedNacre",8,.022)
            torus("Terrace border • upper collar",(px,y,2.64),.34,.045,"AgedBrass",major_segments=24)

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
# FBX export and material batching require meshes. Preserve the fine brass
# rails and inlays authored as curves.
bpy.ops.object.select_all(action="DESELECT")
curves=[obj for obj in bpy.context.scene.objects if obj.type=="CURVE"]
for obj in curves: obj.select_set(True)
if curves:
    bpy.context.view_layer.objects.active=curves[0]
    bpy.ops.object.convert(target="MESH")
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
