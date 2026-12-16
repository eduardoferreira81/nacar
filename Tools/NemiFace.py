"""Localized facial shaping on the licensed base, preserving UVs and skin weights."""
import math
from mathutils import Vector


def shape_face(source):
    world=source.matrix_world.copy(); inverse=world.inverted()
    def smooth(a,b,x):
        t=max(0.,min(1.,(x-a)/(b-a)))
        return t*t*(3-2*t)
    def g(x,center,width): return math.exp(-((x-center)/width)**2)
    changed=0
    for vertex in source.data.vertices:
        p=world@vertex.co
        x,y,z=p
        if z<1.49 or z>1.705 or y>-.025: continue
        mask=smooth(1.49,1.53,z)*(1-smooth(1.67,1.705,z))*(1-smooth(-.07,-.025,y))
        if mask<.0001: continue
        ax=abs(x)
        # Narrow the lower jaw, lift the cheekbones and define the brow ridge.
        dx=-x*.13*g(z,1.54,.033)
        dz=.006*g(ax,.061,.025)*g(z,1.603,.023)
        dy=-.009*g(ax,.061,.028)*g(z,1.607,.025)
        dy-=.007*g(ax,.038,.027)*g(z,1.648,.013)
        # A broader bridge and softly raised tip distinguish the profile.
        dy-=.009*g(x,0,.022)*g(z,1.614,.024)
        dz+=.003*g(x,0,.026)*g(z,1.60,.016)
        dy-=.004*g(x,0,.031)*g(z,1.554,.012)
        vertex.co=inverse@(p+Vector((dx,dy,dz))*mask)
        changed+=1
    source.data.update()
    if changed<100: raise RuntimeError('Facial shaping did not reach the base mesh')
    return changed


def add_brows(arm,source):
    import bpy
    from mathutils.bvhtree import BVHTree
    points=[source.matrix_world@v.co for v in source.data.vertices]
    surface=BVHTree.FromPolygons(points,[tuple(p.vertices) for p in source.data.polygons])
    verts=[]; faces=[]
    for side in (-1,1):
        start=len(verts)
        for i in range(17):
            t=i/16; x=side*(.018+.055*t)
            z=1.646+.006*math.sin(math.pi*t)-.005*t
            width=.001+.0035*math.sin(math.pi*t)**.65
            for j in range(5):
                u=j/4*2-1
                hit,_,_,_=surface.ray_cast(Vector((x,-1,z+u*width)),Vector((0,1,0)),2)
                if hit is None: raise RuntimeError('Eyebrow projection missed')
                verts.append((x,hit.y-.0015-.0025*(1-u*u)*math.sin(math.pi*t),z+u*width))
            if i:
                for j in range(4):
                    a=start+(i-1)*5+j
                    faces.append((a,a+1,a+6,a+5))
    mesh=bpy.data.meshes.new('Nemi brows'); mesh.from_pydata(verts,[],faces); mesh.update()
    obj=bpy.data.objects.new('NemiBrows',mesh); bpy.context.collection.objects.link(obj)
    obj.parent=arm; obj.matrix_parent_inverse=arm.matrix_world.inverted()
    group=obj.vertex_groups.new(name='Head'); group.add(list(range(len(verts))),1,'REPLACE')
    mod=obj.modifiers.new('Head rig','ARMATURE'); mod.object=arm
    for face in mesh.polygons: face.use_smooth=True


def add_eyes(arm,source):
    import bpy
    from mathutils.bvhtree import BVHTree
    surface=BVHTree.FromPolygons([source.matrix_world@v.co for v in source.data.vertices],
                              [tuple(p.vertices) for p in source.data.polygons])
    for side in (-1,1):
        x=side*.039; z=1.627
        hit,_,_,_=surface.ray_cast(Vector((x,-1,z)),Vector((0,1,0)),2)
        if hit is None: raise RuntimeError('Eye projection missed')
        for name,dx,dy,dz,scale in [
            ('NemiEyeWhite',0,-.002,0,(.019,.006,.008)),
            ('NemiIris',0,-.007,0,(.006,.003,.006)),
            ('NemiPupil',0,-.0095,0,(.0026,.0015,.0035)),
            ('NemiEyeLight',-.0015,-.0105,.0025,(.0014,.001,.0014))]:
            bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,
                location=(x+dx,hit.y+dy,z+dz))
            obj=bpy.context.object; obj.name=name+('L' if side<0 else 'R')
            obj.data.transform(__import__('mathutils').Matrix.Diagonal((*scale,1)))
            # Bake the object transform into world-space vertices for the shared rig.
            obj.data.transform(obj.matrix_world); obj.matrix_world=__import__('mathutils').Matrix.Identity(4)
            obj.parent=arm; obj.matrix_parent_inverse=arm.matrix_world.inverted()
            group=obj.vertex_groups.new(name='Head'); group.add(list(range(len(obj.data.vertices))),1,'REPLACE')
            mod=obj.modifiers.new('Head rig','ARMATURE'); mod.object=arm
            for face in obj.data.polygons: face.use_smooth=True
