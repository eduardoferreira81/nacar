"""Nemi costume study. Fits garment panels to the weighted anatomical surface."""
import bpy, math, sys
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Tools'))
import GenerateEshiraRigged as g
folder=root/'Assets/Art/Studies/MakeHumanBase'
bpy.ops.wm.open_mainfile(filepath=str(folder/'nacar-anatomy-rig-study.blend'))
bpy.context.preferences.filepaths.save_version=0
body=bpy.data.objects['Nacar anatomy study']
arm=bpy.data.objects['Nacar_Anatomy_Rig']
for key,col,metal,rough in [
 ('cloth',(.018,.105,.13),.08,.7),('lining',(.28,.045,.065),.02,.72),
 ('leather',(.105,.049,.028),.06,.55),('brass',(.5,.28,.10),.72,.3),
 ('pearl',(.52,.82,.78),.38,.22)]:
 g.MATS[key]=g.make_material('Nemi / '+key,col,metal,rough)
# Procedural weave and wear survive in the editable Blender source.
for key,scale,strength in [('cloth',170,.22),('lining',210,.18),('leather',95,.25),('brass',65,.12)]:
 mat=g.MATS[key]; nodes=mat.node_tree.nodes; links=mat.node_tree.links
 shader=nodes.get('Principled BSDF')
 noise=nodes.new('ShaderNodeTexNoise'); noise.inputs['Scale'].default_value=scale
 noise.inputs['Detail'].default_value=3
 bump=nodes.new('ShaderNodeBump'); bump.inputs['Strength'].default_value=strength
 bump.inputs['Distance'].default_value=.007
 links.new(noise.outputs['Fac'],bump.inputs['Height'])
 links.new(bump.outputs['Normal'],shader.inputs['Normal'])
# Copy selected faces and original weights to fitted clothing surfaces.
def garment(name,selector,material,offset):
 mesh=body.data
 faces=[p for p in mesh.polygons if selector(p.center)]
 ids=sorted({i for p in faces for i in p.vertices})
 remap={old:new for new,old in enumerate(ids)}
 verts=[tuple(mesh.vertices[i].co+mesh.vertices[i].normal*offset) for i in ids]
 polys=[tuple(remap[i] for i in p.vertices) for p in faces]
 data=bpy.data.meshes.new(name); data.from_pydata(verts,[],polys); data.update()
 ob=bpy.data.objects.new(name,data); bpy.context.collection.objects.link(ob)
 data.materials.append(g.MATS[material])
 for p in data.polygons: p.use_smooth=True
 # Relax the cut boundary before subdivision to remove polygon stair steps.
 import bmesh
 bm=bmesh.new(); bm.from_mesh(data)
 boundary=[v.index for v in bm.verts if any(e.is_boundary for e in v.link_edges)]
 bm.free()
 if boundary:
  edge_group=ob.vertex_groups.new(name='Cut edge')
  edge_group.add(boundary,1,'REPLACE')
  smooth=ob.modifiers.new('Relax cut edges','SMOOTH')
  smooth.vertex_group=edge_group.name; smooth.factor=1; smooth.iterations=12
 sub=ob.modifiers.new('Tailored surface','SUBSURF'); sub.levels=1
 for source in body.vertex_groups:
  group=ob.vertex_groups.new(name=source.name)
  for new,old in enumerate(ids):
   for weight in mesh.vertices[old].groups:
    if weight.group==source.index: group.add([new],weight.weight,'REPLACE')
 ob.parent=arm
 mod=ob.modifiers.new('Garment deformation','ARMATURE'); mod.object=arm; mod.use_deform_preserve_volume=True
 solid=ob.modifiers.new('Woven thickness','SOLIDIFY'); solid.thickness=.012
 return ob
# A continuous tailored bodice with a shaped collar and room for the body.
profile=[(1.00,.27,-.045,.24),(1.08,.25,-.045,.23),(1.19,.23,-.045,.22),
         (1.33,.25,-.045,.23),(1.48,.32,-.045,.25),(1.58,.34,-.045,.23),
         (1.65,.27,-.045,.18),(1.71,.13,-.045,.13)]
verts=[]; faces=[]; n=48
for z,rx,cy,ry in profile:
 for i in range(n):
  a=math.tau*i/n
  fold=1+.014*math.cos(12*a+z*3)
  verts.append((rx*math.cos(a)*fold,cy+ry*math.sin(a)*fold,z))
for row in range(len(profile)-1):
 for i in range(n):
  a=row*n+i; b=row*n+(i+1)%n
  faces.append((a,b,b+n,a+n))
bodice=g.mesh_object('Nemi | tailored tidecloth bodice',verts,faces,'cloth','chest')
g.attach_rig(arm,[bodice])
solid=bodice.modifiers.new('Cloth thickness','SOLIDIFY'); solid.thickness=.012
for z,rx,cy,ry in (profile[0],profile[-1]):
 pts=[(rx*math.cos(math.tau*i/n),cy+ry*math.sin(math.tau*i/n),z) for i in range(n+1)]
 edge=g.curved_tube('Nemi | embroidered collar and hem',pts,.009,'brass','chest')
 g.attach_rig(arm,[edge])
for side in (-1,1):
 garment('Nemi | woven sleeve '+str(side),lambda p,s=side: 1.16<p.z<1.68 and .29<s*p.x<.56,'cloth',.035)
 garment('Nemi | leather gaiter '+str(side),lambda p,s=side: .13<p.z<.52 and 0<s*p.x<.36,'leather',.022)
 garment('Nemi | trousers '+str(side),lambda p,s=side: .49<p.z<.96 and 0<s*p.x<.41,'lining',.024)
# Long divided coat panels follow the pelvis with a scalloped hem.
for side in (-1,1):
 verts=[]; faces=[]
 for row in range(13):
  t=row/12
  for col in range(17):
   u=col/16
   angle=side*(.20+u*2.65)
   radius=.27+.22*t
   fold=.038*t*math.cos(u*math.pi*8)
   verts.append(((radius+fold)*math.sin(angle),(.19+.16*t+fold)*math.cos(angle),
                 1.05-.78*t+.035*t*t*math.cos(u*math.pi*4)))
 for row in range(12):
  for col in range(16):
   a=row*17+col; faces.append((a,a+1,a+18,a+17))
 ob=g.mesh_object('Nemi | split tidecoat '+str(side),verts,faces,'cloth','pelvis')
 g.attach_rig(arm,[ob])
 solid=ob.modifiers.new('Coat hem thickness','SOLIDIFY'); solid.thickness=.014
# Belt and shoulder seams are separate, rigid hardware.
for z in (1.03,1.08):
 pts=[(.29*math.cos(a*math.tau/48),.21*math.sin(a*math.tau/48),z) for a in range(49)]
 ob=g.curved_tube('Nemi | belt edge',pts,.012,'brass','pelvis')
 g.attach_rig(arm,[ob])
g.sphere('Nemi | compass clasp',(0,.23,1.06),(.065,.025,.075),'pearl','pelvis')
# Individually shaped swept locks frame the face and fall behind the shoulders.
g.MATS['hair']=g.make_material('Nemi / dark chestnut hair',(.035,.016,.012),.05,.38)
g.MATS['strand']=g.make_material('Nemi / copper hair glints',(.11,.047,.026),.1,.43)
# Cap only the upper scalp, with a high front hairline.
verts=[]; faces=[]
for row in range(13):
 for col in range(48):
  a=math.tau*col/48
  limit=1.38-.38*math.sin(a)
  phi=limit*row/12
  verts.append((.164*math.sin(phi)*math.cos(a),
                -.015+.15*math.sin(phi)*math.sin(a),2.015+.19*math.cos(phi)))
for row in range(12):
 for col in range(48):
  a=row*48+col; b=row*48+(col+1)%48
  faces.append((a,b,b+48,a+48))
g.mesh_object('Nemi | shaped hair crown',verts,faces,'hair','head')
for i in range(28):
 a=math.pi+math.pi*i/27
 x=.145*math.cos(a); y=.13*math.sin(a)-.035
 pts=[(x*.7,y*.7,2.18),(x*1.15,y*1.15,2.04),
      (x*1.28,y*1.35,1.88),(x*1.48,y*1.55,1.69),
      (x*1.65,y*1.8,1.53+.08*math.cos(i*.7))]
 g.curved_tube('Nemi | swept hair lock '+str(i),pts,.021,'hair','head',[.5,1,1,.85,.08])
 if i%3==0:
  g.curved_tube('Nemi | hair highlight '+str(i),[(a,b-.015,c) for a,b,c in pts],
                .004,'strand','head',[.2,1,.8,.6,.1])
# Distinct boot silhouettes and brass cuffs cover the feet.
for side,suffix in ((-1,'L'),(1,'R')):
 garment('Nemi | fitted boot '+suffix,lambda p,s=side: p.z<.18 and 0<s*p.x<.38,'leather',.016)
 g.torus('Nemi | boot cuff '+suffix,(side*.15,0,.47),.083,.014,
         'brass','shin.'+suffix,'horizontal',32,8)
 g.sphere('Nemi | shoulder clasp '+suffix,(side*.24,-.19,1.60),(.047,.028,.047),
          'brass','chest',24,14)
# Rigid accessory meshes created above need the armature.
for ob in list(bpy.context.scene.objects):
 if ob.type=='MESH' and ob.get('deform_bone') and not ob.modifiers.get('Eshira Armature'):
  g.attach_rig(arm,[ob])
# Body is only a fitting reference. Hide covered skin in the costume study.
body.hide_render=True
body.hide_set(True)
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'nemi-costume-study.blend'))
print('NEMI_COSTUME_STUDY_SAVED')
