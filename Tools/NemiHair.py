"""Sculpted swept locks for Nemi, attached to the head bone."""
import bpy
import math
from mathutils import Vector


def add_hair(arm):
    vertices, faces, coords = [], [], []

    def lock(points, width, depth):
        # Catmull-Rom interpolation gives the lock a continuous silhouette.
        p=[Vector(points[0])]+[Vector(v) for v in points]+[Vector(points[-1])]
        path=[]
        for k in range(1,len(p)-2):
            for j in range(8):
                t=j/8
                a,b,c,d=p[k-1:k+3]
                path.append(.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+
                                  (-a+3*b-3*c+d)*t*t*t))
        path.append(p[-2])
        start=len(vertices)
        for i,center in enumerate(path):
            t=i/(len(path)-1)
            tangent=(path[min(i+1,len(path)-1)]-path[max(0,i-1)]).normalized()
            axis=tangent.cross(Vector((0,1,0)))
            if axis.length<.1: axis=tangent.cross(Vector((1,0,0)))
            axis.normalize()
            normal=tangent.cross(axis).normalized()
            taper=max(.025,math.sin(math.pi*(.15+.85*t))**.72)
            for j in range(8):
                angle=math.tau*j/8
                ridge=1+.10*math.cos(angle*3+t*2)
                vertices.append(tuple(center+taper*(axis*width*math.cos(angle)+normal*depth*ridge*math.sin(angle))))
                coords.append((j/8,t))
            if i:
                for j in range(8):
                    a=start+(i-1)*8+j
                    b=start+(i-1)*8+(j+1)%8
                    faces.append((a,b,b+8,a+8))

    # Fine swept locks cover the crown and blend into the nape.
    for i in range(13):
        u=(i-6)/6
        lock([(u*.095,-.074+abs(u)*.025,1.638-abs(u)*.015),
              (u*.098,-.048,1.699-abs(u)*.035),
              (u*.091,.005,1.738-abs(u)*.040),
              (u*.095,.078,1.698-abs(u)*.035),
              (u*.11,.125,1.61-abs(u)*.025)],.014,.009)
    # Locks sweep from the crown around the ears to the nape.
    for side in (-1,1):
        for i in range(7):
            t=i/6
            x=side*(.035+.075*t)
            y=-.065+.105*t
            lock([(x,y,1.70-.045*t),
                  (side*(.105+.022*t),y+.025,1.64-.035*t),
                  (side*(.118+.014*t),y+.065,1.55-.035*t),
                  (side*(.11+.025*t),y+.085,1.46-.035*t),
                  (side*(.13+.02*t),y+.09,1.40-.035*t)],.025,.012)
    for i in range(9):
        u=(i-4)/4
        lock([(u*.085,.04,1.70-.035*abs(u)),
              (u*.112,.13,1.62-.025*abs(u)),
              (u*.125,.155,1.53),
              (u*.14,.17,1.44),
              (u*.16,.18,1.37+.025*abs(u))],.025,.013)
    data=bpy.data.meshes.new('NemiHair')
    data.from_pydata(vertices,[],faces)
    data.update()
    uv=data.uv_layers.new(name='Along the locks')
    for loop in data.loops:
        uv.data[loop.index].uv=coords[loop.vertex_index]
    obj=bpy.data.objects.new('NemiHair',data)
    bpy.context.collection.objects.link(obj)
    obj.parent=arm
    obj.matrix_parent_inverse=arm.matrix_world.inverted()
    group=obj.vertex_groups.new(name='Head')
    group.add(list(range(len(vertices))),1,'REPLACE')
    modifier=obj.modifiers.new('Head rig','ARMATURE')
    modifier.object=arm
    for face in data.polygons: face.use_smooth=True
