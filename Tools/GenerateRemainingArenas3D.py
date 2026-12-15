"""Original modular arenas: storm crown causeway and stationary spiral observatory."""
import bpy, math, random, os, sys
from mathutils import Vector
ROOT=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
random.seed(813)

def build(region):
 bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
 bpy.context.preferences.filepaths.save_version=0
 folder=os.path.join(ROOT,'Assets','Art','Environments',region); os.makedirs(folder,exist_ok=True)
 colors={'Rock':(.20,.24,.34),'Stone':(.46,.48,.58),'Paving':(.46,.48,.58),'Metal':(.66,.47,.25),
         'Energy':(.30,.68,.90),'Glass':(.48,.69,.65),'Cloth':(.40,.39,.61)}
 if region=='Espiral': colors.update({'Rock':(.25,.29,.31),'Stone':(.67,.63,.53),'Energy':(.37,.84,.73)})
 mats={}
 for key,col in colors.items():
  m=bpy.data.materials.new(region+' '+key); m.diffuse_color=(*col,1); mats[key]=m
 def assign(o,key):
  o.data.materials.clear(); o.data.materials.append(mats[key]); return o
 def cone(x,y,z,r1,r2,h,key,n=16):
  bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r1,radius2=r2,depth=h,location=(x,y,z))
  return assign(bpy.context.object,key)
 def rod(a,b,r,key):
  a,b=Vector(a),Vector(b); d=b-a
  o=cone(*((a+b)/2),r,r,d.length,key,8); o.rotation_euler=d.to_track_quat('Z','Y').to_euler()
 def ring(x,y,z,r,key,vertical=False):
  bpy.ops.mesh.primitive_torus_add(major_segments=64,minor_segments=8,major_radius=r,minor_radius=.075,location=(x,y,z))
  o=bpy.context.object
  if vertical: o.rotation_euler[0]=math.pi/2
  assign(o,key)
 def outcrop(x,y,z,r,h,key):
  # Unequal layers and a leaning summit give the rock a weathered silhouette.
  n=random.randint(9,14)
  radial=[random.uniform(.76,1.18) for i in range(n)]
  lean=random.uniform(-.35,.35)*r
  verts=[]; faces=[]
  for level,width in ((0,.72),(.18,1),(.44,.90),(.48,.95),(.76,.58),(1,.28)):
   for i in range(n):
    a=math.tau*i/n
    verts.append((x+math.cos(a)*r*width*radial[i]+lean*level,
                  y+math.sin(a)*r*.72*width*radial[i],
                  z+h*(level-random.uniform(0,.035)*level)))
  for row in range(5):
   for i in range(n):
    a=row*n+i; b=row*n+(i+1)%n
    faces.append((a,b,b+n,a+n))
  faces.append(tuple(range(5*n,6*n)))
  mesh=bpy.data.meshes.new('Weathered basalt'); mesh.from_pydata(verts,[],faces); mesh.update()
  o=bpy.data.objects.new('Weathered basalt',mesh); bpy.context.collection.objects.link(o); assign(o,key)
 def gate(y):
  for s in (-1,1):
   # The arch springs above the combat sightline. Low side beacons remain
   # visible beside the path without crossing the actors.
   cone(s*8.4,y,4.0,.48,.26,8.0,'Stone',8)
   for z in (1.0,4.0,7.6): ring(s*8.4,y,z,.46,'Metal')
   cone(s*8.4,y,8.6,.29,.02,1.2,'Energy',6)
  for i in range(24):
   a=math.pi*i/24; b=math.pi*(i+1)/24
   rod((8.4*math.cos(a),y,7.6+2.1*math.sin(a)),(8.4*math.cos(b),y,7.6+2.1*math.sin(b)),.14,'Metal')
 if region=='Tormentas':
  bpy.ops.mesh.primitive_cube_add(size=1,location=(0,4.5,-.26))
  o=bpy.context.object; o.scale=(12,28,.42)
  bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); assign(o,'Rock')
  mesh=bpy.data.meshes.new('Continuous storm paving')
  mesh.from_pydata([(-6,-9.5,0),(6,-9.5,0),(6,18.5,0),(-6,18.5,0)],[],[(0,1,2,3)])
  mesh.update()
  uv=mesh.uv_layers.new(name='World paving UV')
  for loop in mesh.loops:
   v=mesh.vertices[loop.vertex_index].co; uv.data[loop.index].uv=(v.x*.18,v.y*.18)
  o=bpy.data.objects.new('Storm paving',mesh); bpy.context.collection.objects.link(o); assign(o,'Paving')
  for s in (-1,1):
   rod((s*5.8,-9,.05),(s*5.8,18,.05),.10,'Metal')
   for y in range(-7,20,4):
    cone(s*7.8,y,-4,2.4,.1,8,'Rock',9)
    cone(s*6.7,y,1.4,.35,.19,3,'Metal',10)
    for z in (2.1,2.5,2.9): ring(s*6.7,y,z,.48,'Energy')
    cone(s*6.7,y,3.5,.23,.01,.85,'Energy',6)
  for y in (6,12,18): gate(y)
  for s in (-1,1):
   for y in (20,29,38):
    x=s*random.uniform(10,18)
    outcrop(x,y,-9,random.uniform(3.5,6),random.uniform(12,19),'Rock')
    outcrop(x+2,y+1,-7,2.6,random.uniform(8,13),'Stone')
    ring(x,y,4.1,2,'Energy')
 else:
  cone(0,0,-.65,13,13,1.2,'Rock',96)
  floor=cone(0,0,-.02,12.6,12.6,.12,'Paving',96)
  uv=floor.data.uv_layers.active
  for loop in floor.data.loops:
   v=floor.data.vertices[loop.vertex_index].co
   uv.data[loop.index].uv=(v.x*.18,v.y*.18)
  for r in (4.8,5.1,10.8,12): ring(0,0,.07,r,'Metal')
  for i in range(24):
   a=math.tau*i/24
   rod((5.3*math.cos(a),5.3*math.sin(a),.07),(10.6*math.cos(a),10.6*math.sin(a),.07),.035,'Metal')
  for x in (-9,9):
   for y in (-5,3,9):
    cone(x,y,1.6,.62,.38,3.2,'Stone',10); ring(x,y,2.8,.52,'Metal')
    cone(x,y,3.5,.28,.04,.8,'Energy',6)
  # A stationary instrument rises behind the encounter; concentric armillary rings.
  for x in (-5,5):
   cone(x,10,1.8,.8,.45,3.6,'Stone',12)
   rod((x,10,3),(0,10,6.5),.22,'Metal')
  ring(0,10,6.2,3.7,'Metal',True); ring(0,10,6.2,3.1,'Energy',True)
  ring(0,10,6.2,2.2,'Metal',True)
  cone(0,10,6.2,.65,.65,1.4,'Glass',12)
  for i in range(12):
   a=math.tau*i/12
   cone(3.7*math.cos(a),10,6.2+3.7*math.sin(a),.18,.18,.26,'Energy',8)
  # Individually spaced inlays and graduation marks on the observatory dial.
  # Keep the central combat area clear and the inlays almost flush with stone.
  def arc_band(radius0,radius1,a0,a1,z,key,segments=4):
   verts=[]; faces=[]
   for j in range(segments+1):
    a=a0+(a1-a0)*j/segments
    for r in (radius0,radius1):
     verts.append((r*math.cos(a),r*math.sin(a),z))
   for j in range(segments):
    k=2*j; faces.append((k,k+1,k+3,k+2))
   mesh=bpy.data.meshes.new('Dial inlay')
   mesh.from_pydata(verts,[],faces); mesh.update()
   obj=bpy.data.objects.new('Dial inlay',mesh)
   bpy.context.collection.objects.link(obj); assign(obj,key)
  for i in range(48):
   a=math.tau*i/48
   arc_band(10.95,11.65,a+.012,a+math.tau/48-.012,.052,
            'Glass' if i%4==0 else 'Stone',3)
   arc_band(5.25,5.65 if i%4==0 else 5.43,a-.006,a+.006,.055,'Metal',1)
  for i in range(12):
   a=math.tau*i/12
   arc_band(6.0,10.4,a+.025,a+.037,.052,'Glass',12)
  # Raised meridian graduations and a second, tilted armillary ring.
  bpy.ops.mesh.primitive_torus_add(major_segments=80,minor_segments=8,
   major_radius=2.65,minor_radius=.055,location=(0,10,6.2))
  tilted=bpy.context.object; tilted.rotation_euler=(math.pi/2,.38,.25)
  assign(tilted,'Metal')
  for i in range(36):
   a=math.tau*i/36
   r0=3.24; r1=3.54 if i%3==0 else 3.38
   rod((r0*math.cos(a),9.88,6.2+r0*math.sin(a)),
       (r1*math.cos(a),9.88,6.2+r1*math.sin(a)),.035,'Metal')
  for x in (-5,5):
   for z in (.38,1.05,2.8):
    ring(x,10,z,.68 if z<1.1 else .49,'Metal')
   cone(x,10,3.72,.28,.035,.65,'Energy',8)
 for key,mat in mats.items():
  objs=[o for o in bpy.context.scene.objects if o.type=='MESH' and o.data.materials and o.data.materials[0]==mat]
  if not objs: continue
  bpy.ops.object.select_all(action='DESELECT')
  for o in objs: o.select_set(True)
  bpy.context.view_layer.objects.active=objs[0]; bpy.ops.object.join()
  bpy.context.object.name=region+'Arena_'+key
 stem='nacar-'+region.lower()+'-arena-v01'
 bpy.ops.wm.save_as_mainfile(filepath=os.path.join(folder,stem+'.blend'))
 bpy.ops.object.select_all(action='SELECT')
 bpy.ops.export_scene.fbx(filepath=os.path.join(folder,stem+'.fbx'),use_selection=True,object_types={'MESH'},
                         apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False)

requested=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
regions=requested or ['Tormentas','Espiral']
if any(region not in ('Tormentas','Espiral') for region in regions):
 raise ValueError('Região desconhecida')
for region in regions: build(region)
print('NACAR_REMAINING_ARENAS_EXPORTED')
