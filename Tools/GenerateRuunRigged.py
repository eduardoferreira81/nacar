"""Generate Ruun, the skyforge smith, with an articulated hammer strike."""
import os
import sys
import math
import bpy

sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Characters","Ruun")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ("iron",(.16,.20,.24),.72,.32),("copper",(.65,.32,.14),.68,.33),
    ("leather",(.24,.12,.075),.02,.65),("cloth",(.19,.31,.35),.04,.61),
    ("linen",(.72,.66,.52),.02,.69),("skin",(.46,.25,.15),0,.51),
    ("hair",(.20,.095,.055),.02,.62),("steel",(.50,.59,.61),.80,.25),
    ("ember",(.96,.42,.10),.25,.26)]:
    g.MATS[key]=g.make_material("Ruun / "+key,color,metal,rough,
                               (.55,.13,.025) if key=="ember" else None)
arm=g.build_armature(); arm.name="Ruun_Rig"
g.tapered_form("Forge jacket",[(.68,.34,.23,0),(.98,.28,.19,0),
    (1.26,.31,.19,0),(1.52,.37,.20,0),(1.64,.23,.15,0)],"cloth","chest")
g.tapered_form("Leather apron",[(.53,.28,.09,.15),(.91,.24,.09,.15),
    (1.22,.23,.07,.16),(1.49,.18,.05,.16)],"leather","spine")
for side,suffix in ((-1,"L"),(1,"R")):
    g.curved_tube("Apron strap",[(side*.17,.18,1.25),(side*.22,.14,1.55),
        (side*.23,0,1.63),(side*.21,-.15,1.48)],.032,"copper","chest")
    g.segment("Sleeve",(side*.27,0,1.57),(side*.44,0,1.35),.12,"cloth","upper_arm."+suffix,.09)
    g.sphere("Shoulder cap",(side*.32,0,1.59),(.16,.19,.10),"iron","chest")
    g.torus("Shoulder trim",(side*.32,0,1.56),.14,.018,"copper","chest","horizontal")
    g.segment("Gauntlet",(side*.44,0,1.35),(side*.57,.10,1.13),.095,"iron","forearm."+suffix,.071)
    for z in (1.19,1.26,1.33):
        t=(1.35-z)/.22
        g.torus("Gauntlet bands",(side*(.44+.13*t),.10*t,z),.085,.012,"copper","forearm."+suffix,"horizontal",24,6)
    g.sphere("Gloved hand",(side*.58,.12,1.07),(.075,.09,.105),"leather","hand."+suffix)
    for finger in range(4):
        x=side*(.53+finger*.028)
        g.segment("Glove finger",(x,.19,1.07),(x,.20,1.00),.018,"leather","hand."+suffix)
    g.segment("Trouser",(side*.14,0,.79),(side*.16,0,.45),.11,"cloth","thigh."+suffix,.085)
    g.sphere("Knee plate",(side*.16,.07,.44),(.095,.08,.10),"steel","shin."+suffix)
    g.segment("Boot",(side*.16,0,.43),(side*.16,0,.13),.085,"leather","shin."+suffix,.065)
    g.torus("Boot cuff",(side*.16,0,.39),.084,.018,"copper","shin."+suffix,"horizontal")
    g.sphere("Boot toe",(side*.16,.08,.10),(.10,.20,.10),"iron","foot."+suffix)
g.torus("Tool belt",(0,0,1.02),.27,.035,"leather","pelvis","horizontal")
g.sphere("Belt buckle",(0,.24,1.02),(.10,.04,.07),"copper","pelvis")
g.segment("Neck",(0,0,1.61),(0,0,1.79),.085,"skin","neck")
g.sphere("Face",(0,.01,1.95),(.17,.15,.21),"skin","head",32,20)
g.sphere("Hair",(0,-.045,2.06),(.18,.16,.15),"hair","head")
g.sphere("Nose",(0,.16,1.95),(.039,.05,.05),"skin","head")
g.sphere("Beard",(0,.085,1.81),(.14,.115,.16),"hair","head")
for i in range(5):
    x=(i-2)*.045
    g.curved_tube("Beard braid",[(x,.17,1.87),(x*.9,.19,1.76),
        (x*.65,.13,1.68)],.022,"hair","head",[1,1,.2])
for side in (-1,1):
    g.sphere("Eye",(side*.065,.15,1.99),(.038,.017,.020),"linen","head")
    g.sphere("Iris",(side*.065,.166,1.99),(.015,.009,.016),"iron","head")
    g.segment("Brow",(side*.11,.15,2.035),(side*.027,.16,2.02),.019,"hair","head")
g.torus("Forge goggles rim",(0,0,2.10),.17,.025,"leather","head","horizontal")
for side in (-1,1):
    g.sphere("Goggle lens",(side*.083,.14,2.12),(.075,.045,.065),"ember","head")
    g.torus("Lens bezel",(side*.083,.17,2.12),.064,.013,"copper","head","front")
# Hammer is bound to the right hand, so it follows the strike animation.
bone="hand.R"
g.segment("Hammer haft",(.58,.12,.72),(.58,.12,1.78),.044,"leather",bone)
for z in (.76,.91,1.21,1.63,1.75):
    g.torus("Haft ferrule",(.58,.12,z),.047,.012,"copper",bone,"horizontal",24,6)
g.segment("Hammer head",(.25,.12,1.77),(.94,.12,1.77),.16,"iron",bone,.16,8)
for x in (.27,.91):
    g.segment("Forged striking face",(x-.035,.12,1.77),(x+.035,.12,1.77),.19,"steel",bone,.19,8)
for x in (.40,.76):
    g.segment("Head binding",(x-.018,.12,1.77),(x+.018,.12,1.77),.17,"copper",bone,.17,8)
g.sphere("Forge core",(.58,.265,1.77),(.095,.045,.095),"ember",bone)
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name="Ruun_SkinnedMesh"
arm.animation_data_create()
neutral={n:(0,0,0) for n in ("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")}
idle=bpy.data.actions.new("Ruun_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"chest":(.02,0,0),"head":(0,0,.035)}),
                   (41,neutral),(61,{"chest":(-.02,0,0)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
attack=bpy.data.actions.new("Ruun_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(12,{"upper_arm.R":(-.85,0,-.25),"forearm.R":(-.45,0,0),"chest":(-.14,0,.12)}),
                   (22,{"upper_arm.R":(1.0,0,-.16),"forearm.R":(.25,0,0),"chest":(.19,0,-.12)}),
                   (31,{"upper_arm.R":(.55,0,-.10)}),(46,neutral)]:
    g.key_pose(arm,frame,pose)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"ruun-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"ruun-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("RUUN_FBX_READY")
