"""Original Nácar mantle and embroidery, fitted to the licensed base skeleton."""
import bpy
import math
from mathutils import Vector
from mathutils.kdtree import KDTree


def add_mantle(arm, source):
    samples = [(source.matrix_world @ v.co, v) for v in source.data.vertices]
    tree = KDTree(len(samples))
    for i, (point, _) in enumerate(samples):
        tree.insert(point, i)
    tree.balance()

    def rig_mesh(name, vertices, faces):
        data = bpy.data.meshes.new(name)
        data.from_pydata(vertices, [], faces)
        data.update()
        uv=data.uv_layers.new(name='Woven fabric')
        for loop in data.loops:
            p=data.vertices[loop.vertex_index].co
            uv.data[loop.index].uv=(p.x*8, p.z*8)
        obj = bpy.data.objects.new(name, data)
        bpy.context.collection.objects.link(obj)
        obj.parent = arm
        obj.matrix_parent_inverse = arm.matrix_world.inverted()
        groups = {}
        for index, point in enumerate(vertices):
            nearest = tree.find_n(Vector(point), 4)
            weights = {}
            for _, sample, distance in nearest:
                factor = 1.0 / max(.008, distance) ** 2
                for group in samples[sample][1].groups:
                    bone = source.vertex_groups[group.group].name
                    if arm.data.bones.get(bone):
                        weights[bone] = weights.get(bone, 0) + group.weight * factor
            strongest = sorted(weights.items(), key=lambda pair: -pair[1])[:4]
            total = sum(weight for _, weight in strongest)
            for bone, weight in strongest:
                if bone not in groups:
                    groups[bone] = obj.vertex_groups.new(name=bone)
                groups[bone].add([index], weight / total, 'REPLACE')
        modifier = obj.modifiers.new('Nemi skeleton', 'ARMATURE')
        modifier.object = arm
        for face in data.polygons:
            face.use_smooth = True
        return obj

    # Draped back panel with a flared hem and narrow sculpted folds.
    def point(u, t):
        width = .25 + .10 * t
        x = u * width
        y = .115 + .105 * (1-u*u) + .035*t
        y += .018 * math.sin(u*math.pi*5 + t*.7) * (.3+.7*t)
        z = 1.405 - .59*t + .065*t*abs(u)**2
        return (x, y, z)

    verts, faces = [], []
    nu, nt = 40, 22
    for j in range(nt+1):
        for i in range(nu+1):
            verts.append(point(-1+2*i/nu, j/nt))
    for j in range(nt):
        for i in range(nu):
            a = j*(nu+1)+i
            faces.append((a, a+1, a+nu+2, a+nu+1))
    rig_mesh('NemiMantle', verts, faces)

    # Tubular piping and a navigational rose embroidered onto the back.
    verts, faces = [], []
    def tube(path, radius):
        start = len(verts)
        for i, p in enumerate(path):
            p = Vector(p)
            tangent = Vector(path[min(i+1,len(path)-1)])-Vector(path[max(0,i-1)])
            tangent.normalize()
            side = tangent.cross(Vector((0,1,0))).normalized()
            normal = tangent.cross(side).normalized()
            for k in range(6):
                angle = 2*math.pi*k/6
                verts.append(tuple(p+radius*(side*math.cos(angle)+normal*math.sin(angle))))
            if i:
                for k in range(6):
                    a = start+(i-1)*6+k
                    b = start+(i-1)*6+(k+1)%6
                    faces.append((a,b,b+6,a+6))
    def surface(u,t):
        x,y,z = point(u,t)
        return (x,y+.009,z)
    for u in (-.97,.97):
        tube([surface(u,j/32) for j in range(33)],.006)
    for t in (.035,.96):
        tube([surface(-.97+1.94*i/48,t) for i in range(49)],.006)
    # Embroidered rose, designed in panel coordinates.
    for radius in (.21,.25):
        tube([surface(radius*math.cos(a),.48+radius*.48*math.sin(a))
              for a in [2*math.pi*i/64 for i in range(65)]],.004)
    for k in range(8):
        a=2*math.pi*k/8
        tube([surface(r*math.cos(a),.48+r*.48*math.sin(a))
              for r in (.025,.12,.23 if k%2 else .34)],.005)
    # Fine latitude arcs and a repeating stitched border follow the drape.
    for t in (.19,.76):
        tube([surface(-.80+1.60*i/48,t+.025*math.sin(math.pi*i/48))
              for i in range(49)],.0028)
    for side in (-1,1):
        for j in range(8):
            t=.16+j*.092
            tube([surface(side*u,t+dt) for u,dt in
                  ((.86,0),(.91,.018),(.86,.036),(.81,.018),(.86,0))],.0025)
    for k in range(16):
        a=math.tau*k/16
        tube([surface(r*math.cos(a),.48+r*.48*math.sin(a))
              for r in (.265,.285)],.0025)
    rig_mesh('NemiMantleTrim', verts, faces)

    # A fitted shoulder yoke joins the mantle to the cuirass. The neckline
    # follows the neck while the two front ends meet at the brass clasp.
    verts, faces = [], []
    segments, rows = 64, 5
    for j in range(rows+1):
        t=j/rows
        for i in range(segments):
            a=2*math.pi*i/segments
            x=(.085+.19*t)*math.cos(a)
            y=.025+(.09+.095*t)*math.sin(a)
            z=1.465-.075*t-.025*t*abs(math.cos(a))
            verts.append((x,y,z))
    for j in range(rows):
        for i in range(segments):
            a=j*segments+i
            b=j*segments+(i+1)%segments
            faces.append((a,b,b+segments,a+segments))
    rig_mesh('NemiMantleYoke',verts,faces)

    verts, faces = [], []
    # Eight-point clasp at the throat, raised from the fabric.
    center=Vector((0,-.148,1.416))
    verts.append(tuple(center+Vector((0,-.018,0))))
    for i in range(16):
        a=2*math.pi*i/16
        r=.041 if i%2==0 else .020
        verts.append(tuple(center+Vector((r*math.cos(a),0,r*math.sin(a)))))
    for i in range(16):
        faces.append((0,1+i,1+(i+1)%16))
    rig_mesh('NemiMantleClasp',verts,faces)

    # Split tidecoat panels wrap the hips and fall behind the knees. The
    # front remains open for the stride; each panel follows the source rig.
    verts,faces=[],[]
    rows,cols=22,20
    def coat_point(side,u,t):
        angle=side*(.38+u*2.68)
        fold=.018*math.sin(u*math.pi*8+t*.8)*t
        # Fit the waist before letting the panels flare over the hips.
        flare=t*t*(3-2*t)
        rx=.175+.17*flare+fold
        ry=.115+.175*flare+fold
        return Vector((rx*math.sin(angle),.018-ry*math.cos(angle),
                       1.12-.65*t+.055*t*t*math.cos(u*math.pi*2)))
    for side in (-1,1):
        start=len(verts)
        for r in range(rows+1):
            for c in range(cols+1): verts.append(tuple(coat_point(side,c/cols,r/rows)))
        for r in range(rows):
            for c in range(cols):
                a=start+r*(cols+1)+c
                face=(a,a+1,a+cols+2,a+cols+1)
                # The mirrored panel needs opposite winding for outward normals.
                faces.append(tuple(reversed(face)) if side>0 else face)
    rig_mesh('NemiMantleTidecoat',verts,faces)
    verts,faces=[],[]
    for side in (-1,1):
        for u in (.02,.98):
            tube([tuple(coat_point(side,u,j/40)+Vector((side*.004,0,0))) for j in range(41)],.004)
        tube([tuple(coat_point(side,i/48,.98)+Vector((side*.004,0,0))) for i in range(49)],.005)
        # Embroidered tidal contours follow the drape of each coat panel.
        def stitch(u,t):
            p=coat_point(side,u,t)
            a=side*(.38+u*2.68)
            return p+Vector((math.sin(a),-math.cos(a),0))*.0035
        for row in range(3):
            tube([stitch(.07+.86*i/64, .85+row*.037+
                         .012*math.sin(math.tau*(i/64)*3))
                  for i in range(65)],.0016)
        for col in range(6):
            u=.13+col*.148
            tube([stitch(u+du,.78+dt) for du,dt in
                  ((0,-.022),(.021,0),(0,.022),(-.021,0),(0,-.022))],.0018)
    rig_mesh('NemiMantleTidecoatTrim',verts,faces)
