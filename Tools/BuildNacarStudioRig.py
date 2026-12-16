"""Build a weighted Nácar study from the Blender Studio human base."""
import bpy, sys
from pathlib import Path
from mathutils import Vector, Matrix
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Tools'))
import GenerateEshiraRigged as rig
folder=root/'Assets/Art/Studies/BlenderStudioBase'
bpy.ops.wm.open_mainfile(filepath=str(folder/'nacar-human-base.blend'))
body=bpy.data.objects['GEO-body_female_realistic.001']
# Normalize to the Nácar rig's coordinate system, facing +Y.
bpy.context.preferences.filepaths.save_version=0
scale=2.18/1.641407132
transform=Matrix.Scale(scale,4)
for ob in list(bpy.context.scene.objects):
 if ob.type=='MESH':
  ob.data.transform(transform @ ob.matrix_world)
  ob.matrix_world=Matrix.Identity(4)
body.name='Nacar Studio anatomy'
arm=rig.build_armature()
arm.name='Nacar_Studio_Rig'
def distance(point,a,b):
 d=b-a
 t=max(0,min(1,(point-a).dot(d)/max(d.length_squared,1e-9)))
 return (point-(a+t*d)).length
bones=[b for b in arm.data.bones if b.name not in ('root','eye.L','eye.R')]
groups={b.name:body.vertex_groups.new(name=b.name) for b in bones}
for v in body.data.vertices:
 ranked=sorted((distance(v.co,b.head_local,b.tail_local),b.name) for b in bones)[:4]
 weights=[1/(d+.035)**4 for d,_ in ranked]
 for (_,name),w in zip(ranked,weights):
  groups[name].add([v.index],w/sum(weights),'REPLACE')
body.parent=arm
mod=body.modifiers.new('Nacar deformation','ARMATURE'); mod.object=arm; mod.use_deform_preserve_volume=True
for ob in list(bpy.context.scene.objects):
 if ob.type=='MESH' and ob!=body:
  ob.parent=arm
  group=ob.vertex_groups.new(name='head')
  group.add(list(range(len(ob.data.vertices))),1,'REPLACE')
  mod=ob.modifiers.new('Head deformation','ARMATURE'); mod.object=arm
arm['status']='Automatic weights require pose review'
bpy.ops.object.select_all(action='DESELECT')
arm.select_set(True); bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'nacar-studio-rig-study.blend'))
print('STUDIO_RIG_SAVED',len(body.data.vertices),len(bones))


