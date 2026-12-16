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

    def tube(path,radius,closed=True):
        start=len(trim_v); count=len(path); sides=6
        for i,p in enumerate(path):
            prev=(i-1)%count if closed else max(0,i-1)
            nxt=(i+1)%count if closed else min(count-1,i+1)
            tangent=(path[nxt]-path[prev]).normalized()
            axis=tangent.cross(Vector((0,1,0))).normalized()
            other=tangent.cross(axis).normalized()
            for j in range(sides):
                a=math.tau*j/sides
                trim_v.append(tuple(p+radius*(axis*math.cos(a)+other*math.sin(a))))
        for i in range(count if closed else count-1):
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

    # A fitted chart belt sits over the lower cuirass. Project every point
    # onto the same body surface so its edge follows the animated waist.
    belt_v=[]; belt_f=[]; rows,cols=4,36
    for r in range(rows+1):
        t=r/rows
        for c in range(cols+1):
            u=2*c/cols-1
            p=project(.135*u,1.165-.055*t-.012*u,.018+.003*math.sin(math.pi*t))
            if p is None:
                for step in range(1,17):
                    p=project(.135*u*(1-step/18),1.165-.055*t-.012*u,.018+.003*math.sin(math.pi*t))
                    if p is not None: break
            if p is None: raise RuntimeError('Belt projection missed body')
            belt_v.append(tuple(p))
    for r in range(rows):
        for c in range(cols):
            a=r*(cols+1)+c
            belt_f.append((a,a+cols+1,a+cols+2,a+1))
    for r in (0,rows):
        tube([Vector(p)+Vector((0,-.002,0)) for p in belt_v[r*(cols+1):(r+1)*(cols+1)]],.0025,False)

    # Brass compass clasp, with a raised bezel and eight engraved rays.
    cx,cz=0,1.135
    for radius in (.026,.034):
        path=[]
        for i in range(48):
            a=math.tau*i/48
            p=project(cx+radius*math.cos(a),cz+radius*math.sin(a),.030)
            if p is None: raise RuntimeError('Clasp projection missed body')
            path.append(p)
        tube(path,.0028)
    for i in range(8):
        a=math.tau*i/8
        path=[]
        for radius in (.004,.009,.022 if i%2==0 else .015):
            p=project(cx+radius*math.cos(a),cz+radius*math.sin(a),.033)
            if p is None: raise RuntimeError('Clasp ray projection missed body')
            path.append(p)
        tube(path,.002,False)

    # Surveyor's leather cases sit over the belt at the rear hips. Rounded
    # cross sections keep the silhouette soft while the flap has a firm edge.
    case_v=[]; case_f=[]
    def case_point(side, u, v, depth):
        return Vector((side*(.155+u*.073+depth*.035),
                       .125-u*.041+depth*.040, 1.105+v*.078))
    for side in (-1,1):
        start=len(case_v)
        segments=32
        rings=[(-1,.76),(-.83,1),(.83,1),(1,.76)]
        for depth,scale in rings:
            for i in range(segments):
                a=math.tau*i/segments
                u=math.copysign(abs(math.cos(a))**.38,math.cos(a))*scale
                v=math.copysign(abs(math.sin(a))**.38,math.sin(a))*scale
                case_v.append(tuple(case_point(side,u,v,depth)))
        for r in range(len(rings)-1):
            for i in range(segments):
                a=start+r*segments+i; b=start+r*segments+(i+1)%segments
                face=(a,b,b+segments,a+segments)
                case_f.append(face if side>0 else tuple(reversed(face)))
        for ring in (0,len(rings)-1):
            face=tuple(start+ring*segments+i for i in range(segments))
            case_f.append(face if (ring>0)==(side>0) else tuple(reversed(face)))
        # The embossed flap seam and brass catch face outwards.
        tube([case_point(side,u,v,1.035) for u,v in
              [(-.83,.56),(-.72,.20),(-.4,-.06),(0,-.20),
               (.4,-.06),(.72,.20),(.83,.56)]],.0028,False)
        tube([case_point(side,.19*math.cos(math.tau*i/32),
                         -.18+.18*math.sin(math.tau*i/32),1.07)
              for i in range(32)],.0025)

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
    attach('NemiChartBelt',belt_v,belt_f)
    attach('NemiShellArmorTrim',trim_v,trim_f)
    attach('NemiSurveyCases',case_v,case_f)
