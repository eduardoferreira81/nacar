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
# Fit the deform skeleton to the Studio base's anatomical landmarks.
bpy.ops.object.select_all(action='DESELECT')
arm.select_set(True); bpy.context.view_layer.objects.active=arm
bpy.ops.object.mode_set(mode='EDIT')
landmarks={
 'root':((0,0,0),(0,0,.25)),
 'pelvis':((0,0,1.02),(0,0,1.22)),
 'spine':((0,0,1.18),(0,0,1.57)),
 'chest':((0,0,1.52),(0,0,1.81)),
 'neck':((0,0,1.78),(0,.02,1.94)),
 'head':((0,.02,1.91),(0,.02,2.18)),
}
for side,sign in [('L',-1),('R',1)]:
 landmarks.update({
 'upper_arm.'+side:((sign*.30,0,1.75),(sign*.49,.01,1.47)),
 'forearm.'+side:((sign*.49,.01,1.47),(sign*.68,.06,1.19)),
 'hand.'+side:((sign*.68,.06,1.19),(sign*.79,.08,1.04)),
 'thigh.'+side:((sign*.16,0,1.08),(sign*.16,0,.61)),
 'shin.'+side:((sign*.16,0,.61),(sign*.16,0,.18)),
 'foot.'+side:((sign*.16,0,.18),(sign*.16,.23,.07)),
 'eye.'+side:((sign*.065,.19,2.04),(sign*.065,.21,2.04)),
 })
for name,(head,tail) in landmarks.items():
 bone=arm.data.edit_bones[name]
 bone.head=head; bone.tail=tail
bpy.ops.object.mode_set(mode='OBJECT')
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



