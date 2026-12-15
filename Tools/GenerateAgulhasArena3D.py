"""Build the original three encounter route of the Needle Archipelago in Blender."""
import bpy, math, random, os
from mathutils import Vector

random.seed(5719)
root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
out=os.path.join(root,'Assets','Art','Environments','Agulhas')
os.makedirs(out,exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
bpy.context.preferences.filepaths.save_version=0
palette={
 'Basalt':(.19,.25,.29), 'Slate':(.31,.38,.42), 'Path':(.54,.60,.59),
 'Brass':(.66,.43,.20), 'Crystal':(.27,.73,.78), 'Rope':(.43,.32,.22),
 'Cloth':(.38,.58,.61), 'Moss':(.28,.44,.37)}
mats={}
for key,col in palette.items():
 m=bpy.data.materials.new('Agulhas '+key); m.diffuse_color=(*col,1); mats[key]=m

def assign(obj,key):
 obj.data.materials.clear(); obj.data.materials.append(mats[key]); return obj

def cone(loc,r1,r2,depth,key,n=12):
 bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r1,radius2=r2,depth=depth,location=loc)
 return assign(bpy.context.object,key)

def box(loc,scale,key):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
 obj=bpy.context.object; obj.scale=scale
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 return assign(obj,key)

def rod(a,b,r,key):
 a,b=Vector(a),Vector(b); d=b-a
 obj=cone((a+b)/2,r,r,d.length,key,8)
 obj.rotation_euler=d.to_track_quat('Z','Y').to_euler()
 return obj

def crag(x,y,z,r,height):
 verts=[]; faces=[]; n=11
 for j,(factor,level) in enumerate(((1,0),(.86,-.19),(.62,-.46),(.30,-.78),(.06,-1))):
  for i in range(n):
   a=math.tau*i/n; f=factor*r*(.88+random.random()*.22)
   verts.append((x+math.cos(a)*f,y+math.sin(a)*f*.85,z+height*level+random.uniform(-.13,.13)))
 for j in range(4):
  for i in range(n):
   a=j*n+i; b=j*n+(i+1)%n; faces.extend(((a,b,b+n),(a,b+n,a+n)))
 faces.append(tuple(range(n-1,-1,-1)))
 mesh=bpy.data.meshes.new('Fractured basalt'); mesh.from_pydata(verts,[],faces); mesh.update()
 obj=bpy.data.objects.new('Basalt outcrop',mesh); bpy.context.collection.objects.link(obj); assign(obj,'Basalt')

def spire(x,y,z,height,r):
 cone((x,y,z+height*.33),r,r*.54,height*.66,'Slate',7)
 cone((x,y,z+height*.81),r*.54,.025,height*.36,'Slate',7)
 cone((x,y,z+height*.78),r*.29,.015,height*.40,'Crystal',6)

# The recessed bed and individual beveled slabs form one continuous causeway.
# Slab tops stay at zero so actors remain grounded throughout the route.
box((0,0,-.21),(12.8,35.5,.32),'Slate')
verts=[]; faces=[]
paving_rng=random.Random(28147)
def slab(x0,x1,y0,y1):
 bevel=paving_rng.uniform(.025,.045)
 gap=.016
 x0+=gap; x1-=gap; y0+=gap; y1-=gap
 # Clipped corners break up the rectangular outlines.
 cut=paving_rng.uniform(.035,.085)
 outline=[(x0+cut,y0),(x1-cut,y0),(x1,y0+cut),(x1,y1-cut),
          (x1-cut,y1),(x0+cut,y1),(x0,y1-cut),(x0,y0+cut)]
 start=len(verts)
 cx=(x0+x1)/2; cy=(y0+y1)/2
 for z,inset in ((-.07,0),(-.024,0),(0,bevel)):
  for x,y in outline:
   dx=cx-x; dy=cy-y
   verts.append((x+(inset if dx>0 else -inset),y+(inset if dy>0 else -inset),z))
 for row in range(2):
  for j in range(8):
   a=start+row*8+j; b=start+row*8+(j+1)%8
   faces.append((a,b,b+8,a+8))
 faces.append(tuple(start+16+j for j in range(8)))

y=-17.75
while y<17.75-.01:
 depth=min(paving_rng.uniform(.64,.91),17.75-y)
 x=-6.4
 while x<6.4-.01:
  width=min(paving_rng.uniform(.85,1.45),6.4-x)
  if 6.4-x-width<.25: width=6.4-x
  slab(x,x+width,y,y+depth)
  x+=width
 y+=depth
mesh=bpy.data.meshes.new('Hand-cut slate slabs'); mesh.from_pydata(verts,[],faces); mesh.update()
uv=mesh.uv_layers.new(name='World slate UV')
for loop in mesh.loops:
 v=mesh.vertices[loop.vertex_index].co; uv.data[loop.index].uv=(v.x*.16,v.y*.16)
obj=bpy.data.objects.new('Continuous carved slate path',mesh); bpy.context.collection.objects.link(obj); assign(obj,'Path')
for side in (-1,1):
 x=side*6.25
 rod((x,-17.5,.04),(x,17.5,.04),.09,'Brass')
 for i in range(18):
  y=-17+i*2
  cone((x,y,.37),.12,.10,.74,'Slate',8)
  cone((x,y,.80),.17,.03,.26,'Crystal',6)
  if i<17: rod((x,y,.53),(x,y+2,.53),.035,'Rope')
 for y in (-16,-11,-7,0,7,14):
  crag(side*7.0,y,-.1,3.2,8.5)
  spire(side*8.4,y,-.15,random.uniform(3,6),.80)
  cone((side*6.7,y,.02),.75,.68,.13,'Moss',12)
 # Tall needles flank the route without blocking the battle camera.
 for y in (4,11,18,25):
  x=side*(12+random.random()*3)
  crag(x,y,-2,4.0,12)
  spire(x,y,-2,random.uniform(8,13),1.7)
  for k in range(3): spire(x+random.uniform(-2,2),y+random.uniform(-2,2),-1,random.uniform(2,5),.5)

# Side landmarks mark encounters without crossing the camera's view of the team.
for y in (6.0,11.5,17.0):
 for side in (-1,1):
  x=side*6.1
  cone((x,y,1.8),.53,.39,3.6,'Slate',8)
  cone((x,y,3.55),.54,.54,.15,'Brass',12)
  cone((x,y,4.1),.28,.015,.95,'Crystal',6)
 for side in (-1,1):
  # Broken arches run along the edge and curve away from the walkway.
  for i in range(8):
   a=math.pi*i/16; b=math.pi*(i+1)/16
   rod((side*(6.1+1.1*math.sin(a)),y+1.8*(1-math.cos(a)),3.5+2.2*math.sin(a)),
       (side*(6.1+1.1*math.sin(b)),y+1.8*(1-math.cos(b)),3.5+2.2*math.sin(b)),.12,'Brass')
 # Suspended cloth pennants sit at the sides of the passage.
 for side in (-1,1):
  box((side*5.75,y,2.9),(.58,.055,1.15),'Cloth')

for x,y,z in ((-19,30,2),(13,35,4),(-5,44,6),(27,45,7)):
 crag(x,y,z,4,9)
 spire(x,y,z,5,1.2)

for key,mat in mats.items():
 objs=[o for o in bpy.context.scene.objects if o.type=='MESH' and o.data.materials and o.data.materials[0]==mat]
 if not objs: continue
 bpy.ops.object.select_all(action='DESELECT')
 for o in objs: o.select_set(True)
 bpy.context.view_layer.objects.active=objs[0]
 bpy.ops.object.join()
 bpy.context.object.name='AgulhasArena_'+key
 bpy.context.object.data.materials.clear(); bpy.context.object.data.materials.append(mat)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out,'nacar-agulhas-route-source-v01.blend'))
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=os.path.join(out,'nacar-agulhas-route-v01.fbx'),use_selection=True,
 object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_anim=False)
print('NACAR_AGULHAS_ROUTE_EXPORTED')
