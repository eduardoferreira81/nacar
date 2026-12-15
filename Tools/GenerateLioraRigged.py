"""Create Liora's original skinned model and bow animations in Blender."""
import os
import sys
import math
import bpy
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,'Assets','Art','Characters','Liora')
models=os.path.join(root,'Assets','Resources','Characters','Models')
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ('skin',(.66,.36,.24),0,.45),('hair',(.10,.19,.23),.15,.45),
    ('coat',(.12,.39,.45),.14,.5),('cloth',(.25,.60,.65),.1,.5),
    ('dark',(.07,.14,.20),.12,.55),('silver',(.51,.68,.70),.78,.28),
    ('gold',(.76,.52,.23),.72,.28),('glass',(.23,.76,.87),.3,.22)]:
    g.MATS[key]=g.make_material('Liora / '+key,color,metal,rough,(.12,.48,.65) if key=='glass' else None)
arm=g.build_armature(); arm.name='Liora_Rig'
g.tapered_form('Tide coat',[(.38,.34,.24,-.02),(.61,.32,.22,0),(.99,.21,.16,0),(1.19,.23,.17,0)],'coat','pelvis')
g.tapered_form('Bodice',[(1.08,.21,.15,0),(1.31,.27,.17,0),(1.52,.29,.16,0),(1.62,.22,.13,0)],'cloth','chest')
g.torus('Belt',(0,0,1.08),.23,.025,'gold','pelvis','horizontal')
g.sphere('Compass clasp',(0,.18,1.09),(.065,.028,.07),'glass','pelvis')
for side in (-1,1):
    g.flowing_cloth_panel('Split coat tail',[(side*.15,-.12,1.03,.095),(side*.21,-.16,.80,.13),(side*.28,-.20,.53,.16),(side*.34,-.23,.31,.13)],'coat','pelvis')
    g.curved_tube('Coat seam',[(side*.21,-.12,1.03),(side*.30,-.16,.80),(side*.40,-.20,.53),(side*.46,-.23,.31)],.012,'gold','pelvis')
    shoulder=(side*.24,0,1.59); elbow=(side*.43,0,1.36); wrist=(side*.53,.04,1.12)
    suffix='L' if side<0 else 'R'
    g.segment('Sleeve',shoulder,elbow,.105,'coat','upper_arm.'+suffix,.08)
    g.sphere('Shoulder',(side*.27,0,1.58),(.13,.15,.11),'silver','chest')
    g.segment('Bracer',elbow,wrist,.08,'dark','forearm.'+suffix,.06)
    g.torus('Bracer trim',wrist,.066,.014,'gold','forearm.'+suffix,'horizontal',24,8)
    g.sphere('Glove',(side*.55,.07,1.05),(.072,.095,.10),'dark','hand.'+suffix)
    g.segment('Leg',(side*.13,0,.78),(side*.15,0,.43),.09,'dark','thigh.'+suffix,.07)
    g.segment('Boot shaft',(side*.15,0,.43),(side*.15,0,.14),.075,'coat','shin.'+suffix,.055)
    g.torus('Boot rim',(side*.15,0,.42),.073,.014,'gold','shin.'+suffix,'horizontal',24,8)
    g.sphere('Boot',(side*.15,.065,.105),(.09,.18,.105),'dark','foot.'+suffix)
g.segment('Neck',(0,0,1.60),(0,0,1.80),.07,'skin','neck')
g.sphere('Face',(0,.01,1.96),(.155,.145,.205),'skin','head',32,20)
g.sphere('Hair',(0,-.045,2.06),(.175,.15,.15),'hair','head')
for side in (-1,1):
    g.sphere('Eye',(side*.061,.152,1.99),(.03,.014,.017),'silver','head',18,12)
    g.sphere('Iris',(side*.061,.165,1.99),(.014,.009,.015),'glass','head',16,10)
    g.curved_tube('Hair lock',[(side*.10,.01,2.13),(side*.16,-.04,2.01),(side*.16,-.11,1.83),(side*.21,-.13,1.66)],.038,'hair','head',[1,1,.7,.1])
g.sphere('Nose',(0,.15,1.96),(.022,.026,.032),'skin','head',16,10)
g.torus('Goggle rim',(0,.10,2.13),.105,.020,'gold','head','front',36,8)
g.sphere('Goggle lens',(0,.11,2.13),(.081,.023,.081),'glass','head')
# Curved bow and taut string follow the left hand.
g.curved_tube('Bow limb',[(-.57,.12,.33),(-.77,.12,.61),(-.83,.12,1.04),(-.77,.12,1.48),(-.57,.12,1.76)],.036,'silver','hand.L',[.35,.85,1,.85,.35])
g.segment('Bow string',(-.57,.12,.33),(-.57,.12,1.76),.009,'gold','hand.L',sides=10)
g.sphere('Bow lens',(-.82,.13,1.05),(.057,.045,.075),'glass','hand.L')
parts=[obj for obj in bpy.context.scene.objects if obj.type=='MESH']
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name='Liora_SkinnedMesh'
arm.animation_data_create()
names=('chest','head','upper_arm.L','forearm.L','upper_arm.R','forearm.R')
neutral={name:(0,0,0) for name in names}
idle=bpy.data.actions.new('Liora_Idle'); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{'chest':(.018,0,0),'head':(0,0,.035)}),(41,neutral),(61,{'chest':(-.018,0,0)}),(81,neutral)]: g.key_pose(arm,frame,pose)
cast=bpy.data.actions.new('Liora_Cast'); cast.use_fake_user=True; arm.animation_data.action=cast
for frame,pose in [(1,neutral),(9,{'upper_arm.L':(0,.55,0),'upper_arm.R':(0,-.5,0)}),(17,{'upper_arm.L':(0,.90,-.15),'forearm.R':(0,-.65,0),'chest':(.05,0,-.15)}),(28,{'upper_arm.L':(0,.35,0)}),(40,neutral)]: g.key_pose(arm,frame,pose)
arm.animation_data.action=idle; bpy.context.scene.frame_set(1)
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,'liora-rigged-source-v01.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,'liora-rigged-v01.fbx'),object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print('LIORA_FBX_READY')
