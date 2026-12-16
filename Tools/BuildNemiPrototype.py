"""Build the licensed, recolored Nemi prototype FBX. Run in Blender background."""
import bpy, math
import sys, os
from pathlib import Path
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Tools'))
from NemiMantle import add_mantle
from NemiHair import add_hair
from NemiShellArmor import add_shell_armor
from NemiFace import shape_face, add_brows, add_eyes
src=root/'Assets/Art/Characters/Nemi/Source/knight-cc0.glb'
out=root/'Assets/Resources/Characters/Models/NemiFinal'
mobile=os.environ.get('NACAR_NEMI_MOBILE')=='1'
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(src))
bpy.data.objects.remove(bpy.data.objects['Icosphere'],do_unlink=True)
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
arm.name='NemiPrototypeRig'
# Preserve the rig while reducing the expensive source mesh for mobile.
for mesh in [o for o in bpy.context.scene.objects if o.type=='MESH']:
 bpy.ops.object.select_all(action='DESELECT')
 mesh.select_set(True); bpy.context.view_layer.objects.active=mesh
 modifier=mesh.modifiers.new('Mobile reduction','DECIMATE')
 modifier.ratio=.16 if mobile else .35
 bpy.ops.object.modifier_move_to_index(modifier=modifier.name,index=0)
 bpy.ops.object.modifier_apply(modifier=modifier.name)
 print('REDUCED',mesh.name,len(mesh.data.vertices))
source=next(o for o in bpy.context.scene.objects if o.type=='MESH')
print('NEMI_FACE_SHAPED',shape_face(source))
add_mantle(arm,source)
add_hair(arm)
add_brows(arm,source)
add_eyes(arm,source)
add_shell_armor(arm,source)
if arm.animation_data: arm.animation_data_clear()
for action in list(bpy.data.actions): bpy.data.actions.remove(action)
def make_action(name,keys):
 act=bpy.data.actions.new(name); arm.animation_data_create(); arm.animation_data.action=act
 for frame,angles in keys:
  for pb in arm.pose.bones:
   pb.rotation_mode='XYZ'; pb.rotation_euler=angles.get(pb.name,(0,0,0))
   pb.keyframe_insert(data_path='rotation_euler',frame=frame,group=pb.name)
 act.use_fake_user=True
 return act
idle=make_action('NemiPrototype_Idle',[(1,{}),(21,{'Spine':(.012,0,0),'Head':(0,.02,0)}),(41,{})])
cast=make_action('NemiPrototype_Cast',[(1,{}),(9,{'RightArm':(0,.35,-.20),'RightForeArm':(.3,0,0)}),
 (17,{'RightArm':(0,.70,-.35),'RightForeArm':(.45,0,0),'Spine':(.06,0,0)}),(32,{})])
arm.animation_data.action=idle
guard=make_action('NemiPrototype_Guard',[(1,{}),(9,{'Spine':(.10,0,.06),'LeftArm':(0,-.45,.35),'LeftForeArm':(.65,0,0),'RightArm':(0,.25,-.25),'Head':(0,0,-.06)}),
 (23,{'Spine':(.10,0,.06),'LeftArm':(0,-.45,.35),'LeftForeArm':(.65,0,0),'RightArm':(0,.25,-.25),'Head':(0,0,-.06)}),(34,{})])
flinch=make_action('NemiPrototype_Flinch',[(1,{}),(5,{'Spine':(-.18,0,.10),'Head':(-.12,0,.06),'LeftArm':(0,-.10,.12),'RightArm':(0,.10,-.12)}),
 (12,{'Spine':(.04,0,-.03)}),(20,{})])
arm.animation_data.action=idle
scene=bpy.context.scene; scene.frame_start=1; scene.frame_end=41; scene.frame_set(1)
bpy.ops.object.select_all(action='DESELECT')
for o in scene.objects:
 if o.type in ('MESH','ARMATURE'): o.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(out/('NemiMobile.fbx' if mobile else 'NemiPrototype.fbx')),use_selection=True,
 object_types={'MESH','ARMATURE'},add_leaf_bones=False,axis_forward='-Z',axis_up='Y',
 apply_scale_options='FBX_SCALE_UNITS',bake_anim=True,bake_anim_use_all_actions=True,
 bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0)
print('NEMI_PROTOTYPE_EXPORTED')

