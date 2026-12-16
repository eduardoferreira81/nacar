"""Fitted nacre scales and brass edging for the Nemi prototype."""
import bpy, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree


def add_shell_armor(arm, source):
    points=[source.matrix_world @ v.co for v in source.data.vertices]
    polygons=[tuple(p.vertices) for p in source.data.polygons]
    surface=BVHTree.FromPolygons(points,polygons)
    tree=KDTree(len(points))
    for i,p in enumerate(points): tree.insert(p,i)
    tree.balance()
    shell_v=[]; shell_f=[]; trim_v=[]; trim_f=[]

    def project(x,z,offset):
        hit,normal,_,_=surface.ray_cast(Vector((x,-1,z)),Vector((0,1,0)),2)
        if hit is None: return None
        # Offset along the ray so neighboring samples keep their ordering.
        return Vector((x,hit.y-offset,z))

    def tube(path,radius):
        start=len(trim_v); count=len(path); sides=6
        for i,p in enumerate(path):
            tangent=(path[(i+1)%count]-path[(i-1)%count]).normalized()
            axis=tangent.cross(Vector((0,1,0))).normalized()
            other=tangent.cross(axis).normalized()
            for j in range(sides):
                a=math.tau*j/sides
                trim_v.append(tuple(p+radius*(axis*math.cos(a)+other*math.sin(a))))
        for i in range(count):
            for j in range(sides):
                trim_f.append((start+i*sides+j,start+i*sides+(j+1)%sides,
                    start+(i+1)%count*sides+(j+1)%sides,start+(i+1)%count*sides+j))

    def scale(cx,cz,width,height,layer):
        # A convex fan with a tapered lower tip and a scalloped upper lip.
        rows,cols=8,12; patch=[]
        for r in range(rows+1):
            t=r/rows
            breadth=max(.035,math.sin(math.pi*(.24+.755*t))**.65)
            for c in range(cols+1):
                u=2*c/cols-1
                x=cx+u*width*.5*breadth
                z=cz+height*(.5-t)+.012*(1-u*u)*(1-t)**3
                p=project(x,z,.009+layer*.004+.018*math.sin(math.pi*t)*(1-u*u))
                if p is None: return
                patch.append(p)
        start=len(shell_v); shell_v.extend(tuple(p) for p in patch)
        for r in range(rows):
            for c in range(cols):
                a=start+r*(cols+1)+c
                shell_f.append((a,a+1,a+cols+2,a+cols+1))
        edge=[patch[c] for c in range(cols+1)]
        edge += [patch[r*(cols+1)+cols] for r in range(1,rows+1)]
        edge += [patch[rows*(cols+1)+c] for c in range(cols-1,-1,-1)]
        edge += [patch[r*(cols+1)] for r in range(rows-1,0,-1)]
        tube(edge,.0022)

    for row,(z,n) in enumerate(((1.43,3),(1.365,4),(1.30,3),(1.235,2))):
        for col in range(n):
            scale((col-(n-1)*.5)*.069,z,.078,.092,3-row)

    # Tailored enamel cuirass under the overlapping pearl scales.
    panel_v=[]; panel_f=[]; rows=18; cols=20
    for r in range(rows+1):
        t=r/rows
        width=.17*(1-t)+.125*t+.026*math.sin(math.pi*t)
        for c in range(cols+1):
            u=2*c/cols-1
            z=1.485-.39*t-.026*(1-u*u)*t**5
            p=project(u*width,z,.006+.003*(1-u*u))
            if p is None:
                for step in range(1,17):
                    p=project(u*width*(1-step/18),z,.008)
                    if p is not None: break
                if p is None: raise RuntimeError('Cuirass projection missed body')
            panel_v.append(p)
    for r in range(rows):
        for c in range(cols):
            a=r*(cols+1)+c
            panel_f.append((a,a+cols+1,a+cols+2,a+1))
    border=panel_v[:cols+1]
    border += [panel_v[r*(cols+1)+cols] for r in range(1,rows+1)]
    border += [panel_v[rows*(cols+1)+c] for c in range(cols-1,-1,-1)]
    border += [panel_v[r*(cols+1)] for r in range(rows-1,0,-1)]
    tube(border,.005)

    def attach(name,verts,faces):
        if not faces: raise RuntimeError('No fitted armor surface: '+name)
        mesh=bpy.data.meshes.new(name); mesh.from_pydata(verts,[],faces); mesh.update()
        uv=mesh.uv_layers.new(name='Woven enamel')
        for loop in mesh.loops:
            p=mesh.vertices[loop.vertex_index].co
            uv.data[loop.index].uv=(p.x*5,p.z*5)
        obj=bpy.data.objects.new(name,mesh); bpy.context.collection.objects.link(obj)
        obj.parent=arm; obj.matrix_parent_inverse=arm.matrix_world.inverted()
        groups={}
        for i,point in enumerate(verts):
            weights={}
            for _,index,distance in tree.find_n(Vector(point),4):
                factor=1/max(.008,distance)**2
                for group in source.data.vertices[index].groups:
                    bone=source.vertex_groups[group.group].name
                    if arm.data.bones.get(bone): weights[bone]=weights.get(bone,0)+group.weight*factor
            best=sorted(weights.items(),key=lambda item:-item[1])[:4]
            total=sum(w for _,w in best)
            for bone,weight in best:
                if bone not in groups: groups[bone]=obj.vertex_groups.new(name=bone)
                groups[bone].add([i],weight/total,'REPLACE')
        mod=obj.modifiers.new('Fitted skeleton','ARMATURE'); mod.object=arm
        for face in mesh.polygons: face.use_smooth=True
    attach('NemiShellArmor',shell_v,shell_f)
    attach('NemiEnamelCuirass',panel_v,panel_f)
    attach('NemiShellArmorTrim',trim_v,trim_f)
