"""Export the Studio anatomy rig as a non-production interchange study."""
import bpy, sys, math
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Art/Studies/BlenderStudioBase'
bpy.ops.wm.open_mainfile(filepath=str(folder/'nacar-studio-rig-study.blend'))
arm=bpy.data.objects['Nacar_Studio_Rig']
bpy.context.preferences.filepaths.save_version=0
arm.animation_data_create()
def action(name,keys):
 act=bpy.data.actions.new(name)
 arm.animation_data.action=act
 for frame,pose in keys:
  for bone in arm.pose.bones:
   bone.rotation_mode='XYZ'
   bone.rotation_euler=pose.get(bone.name,(0,0,0))
   bone.keyframe_insert(data_path='rotation_euler',frame=frame,group=bone.name)
 act.use_fake_user=True
 return act
idle=action('NemiStudy_Idle',[(1,{}),(21,{'chest':(.012,0,0),'head':(0,0,.025)}),(41,{})])
cast=action('NemiStudy_Cast',[(1,{}),(10,{'upper_arm.R':(0,-.35,-.22),'forearm.R':(0,-.4,0)}),
 (20,{'upper_arm.R':(0,-.7,-.35),'forearm.R':(0,-.3,0),'chest':(.04,0,0)}),(36,{})])
arm.animation_data.action=idle
scene=bpy.context.scene; scene.frame_start=1; scene.frame_end=41; scene.frame_set(1)
bpy.ops.object.select_all(action='DESELECT')
for ob in scene.objects:
 if ob.type in {'MESH','ARMATURE'}: ob.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'nacar-studio-animation-study.blend'))
bpy.ops.export_scene.fbx(filepath=str(folder/'nacar-studio-study.fbx'),use_selection=True,
 object_types={'MESH','ARMATURE'},add_leaf_bones=False,axis_forward='-Z',axis_up='Y',
 bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
 bake_anim_simplify_factor=0)
print('STUDIO_EXPORT_COMPLETE')
