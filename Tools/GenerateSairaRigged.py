"""Original Nácar navigator Saira, a shield bearer from the salt terraces."""
import os
import sys
import math
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

def ring(*args):
    return g.torus(*args,solid=True)

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,'Assets','Art','Characters','Saira')
models=os.path.join(root,'Assets','Resources','Characters','Models')
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ('skin',(.36,.18,.11),0,.48),('hair',(.08,.055,.09),.08,.53),
    ('cloth',(.47,.12,.19),.08,.61),('silk',(.75,.43,.30),.1,.48),
    ('shell',(.68,.76,.70),.62,.28),('brass',(.72,.49,.23),.75,.27),
    ('dark',(.10,.15,.18),.25,.46),('pearl',(.32,.79,.68),.3,.23)]:
    g.MATS[key]=g.make_material('Saira / '+key,color,metal,rough,(.10,.32,.24) if key=='pearl' else None)
arm=g.build_armature(); arm.name='Saira_Rig'
g.tapered_form('Layered mantle',[(.62,.34,.23,0),(.90,.29,.19,0),(1.12,.22,.16,0),(1.48,.30,.18,0),(1.61,.22,.14,0)],'cloth','chest')
g.tapered_form('Waist armor',[(.98,.27,.19,0),(1.10,.25,.18,0),(1.23,.26,.18,0)],'shell','pelvis')
ring('Belt edge',(0,0,1.10),.24,.022,'brass','pelvis','horizontal')
for side,suffix in ((-1,'L'),(1,'R')):
    g.flowing_cloth_panel('Mantle streamer',[(side*.14,-.12,1.48,.09),(side*.21,-.19,1.16,.12),
        (side*.28,-.24,.82,.14),(side*.37,-.30,.49,.11)],'silk','chest')
    g.segment('Upper sleeve',(side*.26,0,1.57),(side*.43,0,1.34),.105,'cloth','upper_arm.'+suffix,.08)
    g.sphere('Shell shoulder',(side*.31,0,1.58),(.16,.19,.105),'shell','chest')
    g.segment('Bracer',(side*.43,0,1.34),(side*.54,.06,1.12),.085,'dark','forearm.'+suffix,.065)
    ring('Bracer cuff',(side*.54,.06,1.13),.07,.018,'brass','forearm.'+suffix,'horizontal',24,8)
    g.sphere('Glove',(side*.55,.08,1.05),(.08,.10,.11),'dark','hand.'+suffix)
    g.segment('Thigh',(side*.13,0,.79),(side*.15,0,.44),.11,'dark','thigh.'+suffix,.08)
    g.sphere('Knee',(side*.15,.07,.44),(.09,.09,.10),'shell','shin.'+suffix)
    g.segment('Greave',(side*.15,0,.43),(side*.15,0,.14),.079,'cloth','shin.'+suffix,.058)
    for z in (.20,.34): ring('Greave trim',(side*.15,0,z),.072,.013,'brass','shin.'+suffix,'horizontal',24,6)
    g.sphere('Boot',(side*.15,.08,.105),(.10,.20,.105),'dark','foot.'+suffix)
g.segment('Neck',(0,0,1.60),(0,0,1.79),.076,'skin','neck')
g.sculpted_head('Face',(0,.01,1.95),'skin','head')
g.sphere('Hair crown',(0,-.04,2.06),(.18,.16,.15),'hair','head')
g.sphere('Nose',(0,.15,1.95),(.024,.034,.037),'skin','head')
g.curved_tube('Mouth',[(-.042,.136,1.89),(0,.151,1.883),(.042,.136,1.89)],.007,'cloth','head',[.3,1,.3])
for side in (-1,1):
    eye_bone='eye.L' if side<0 else 'eye.R'
    g.sphere('Eye',(side*.061,.145,1.99),(.032,.016,.018),'shell',eye_bone,18,12)
    g.sphere('Iris',(side*.061,.159,1.99),(.014,.009,.016),'pearl',eye_bone,16,10)
    g.curved_tube('Upper eyelid',[(side*.030,.147,1.994),(side*.060,.158,2.010),(side*.093,.139,1.994)],.009,'hair','head',[.3,1,.3])
    g.curved_tube('Eyebrow',[(side*.028,.147,2.034),(side*.065,.151,2.045),(side*.107,.124,2.028)],.012,'hair','head',[.6,1,.25])
    g.sphere('Ear',(side*.157,0,1.95),(.035,.043,.065),'skin','head')
    ring('Earring',(side*.174,.018,1.88),.035,.010,'brass','head','front',24,8)
    g.curved_tube('Hair braid',[(side*.13,-.02,2.11),(side*.17,-.10,1.99),(side*.15,-.18,1.80),
        (side*.19,-.19,1.66)],.045,'hair','head',[1,1,.8,.35])
    g.torus('Braid ring',(side*.18,-.19,1.71),.039,.013,'brass','head','horizontal',24,8)
ring('Diadem',(0,0,2.10),.17,.022,'brass','head','horizontal',36,8)
g.sphere('Diadem pearl',(0,.15,2.10),(.045,.025,.054),'pearl','head')
ring('Mantle collar',(0,0,1.60),.19,.024,'brass','chest','horizontal')
ring('Chest clasp rim',(0,.18,1.47),.073,.017,'brass','chest','front')
g.sphere('Chest clasp',(0,.19,1.47),(.054,.026,.061),'pearl','chest')
for side in (-1,1):
    for i in range(3):
        x=side*(.07+i*.052)
        g.curved_tube('Mantle embroidery',[(x,.17,1.24),(x*1.12,.18,1.35),(x*1.20,.16,1.45)],.009,'brass','chest',[.3,1,.3])
# A scalloped shell shield with radial ribs, mounted on the left hand.
bone='hand.L'; cx=-.61; cy=.19; cz=1.12
g.sphere('Shield body',(cx,cy,cz),(.45,.105,.53),'shell',bone,40,24)
for i in range(9):
    angle=-1.18+i*2.36/8
    x=cx+math.sin(angle)*.40; z=cz+math.cos(angle)*.48
    g.curved_tube('Shield rib',[(cx,cy+.09,cz-.35),(cx+(x-cx)*.58,cy+.13,cz+.05),(x,cy+.035,z)],.018,'brass',bone,[.5,1,.35])
g.sphere('Shield pearl',(cx,cy+.14,cz-.20),(.095,.045,.11),'pearl',bone)
ring('Pearl bezel',(cx,cy+.15,cz-.20),.10,.018,'brass',bone,'front',32,8)
g.segment('Short baton',(.55,.09,.67),(.55,.09,1.70),.035,'brass','hand.R')
g.sphere('Baton pearl',(.55,.09,1.73),(.075,.075,.10),'pearl','hand.R')
parts=[obj for obj in bpy.context.scene.objects if obj.type=='MESH']
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name='Saira_SkinnedMesh'
arm.animation_data_create()
def blink(frames):
    for side in ('L','R'):
        eye=arm.pose.bones['eye.'+side]
        for frame,opening in frames:
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path='scale',frame=frame,group=eye.name)
        eye.scale=(1,1,1)
neutral={name:(0,0,0) for name in ('chest','head','upper_arm.L','forearm.L','upper_arm.R','forearm.R')}
idle=bpy.data.actions.new('Saira_Idle'); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{'chest':(.016,0,0)}),(41,neutral),(61,{'head':(0,0,.04)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
blink(((1,1),(28,1),(30,.07),(32,1),(63,1),(65,.07),(67,1),(81,1)))
guard=bpy.data.actions.new('Saira_Guard'); guard.use_fake_user=True; arm.animation_data.action=guard
for frame,pose in [(1,neutral),(10,{'upper_arm.L':(0,.55,0),'forearm.L':(0,.35,0)}),
    (18,{'upper_arm.L':(.12,.90,-.18),'forearm.L':(0,.50,0),'chest':(0,0,-.12)}),
    (28,{'upper_arm.L':(0,.48,0)}),(40,neutral)]: g.key_pose(arm,frame,pose)
blink(((1,1),(19,1),(21,.07),(23,1),(40,1)))
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,'saira-rigged-source-v01.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,'saira-rigged-v01.fbx'),object_types={'ARMATURE','MESH'},
    axis_forward='-Z',axis_up='Y',add_leaf_bones=False,use_armature_deform_only=True,
    bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print('SAIRA_FBX_READY')
