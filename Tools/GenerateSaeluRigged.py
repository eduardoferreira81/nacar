"""Build the original wind archer Saelu, including idle and strike animations."""
import os
import sys
import math
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Characters","Saelu")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ("navy",(.07,.19,.16),.12,.52),("blue",(.22,.46,.32),.18,.46),
    ("sail",(.76,.76,.57),.02,.66),("steel",(.44,.58,.62),.75,.27),
    ("gold",(.74,.48,.22),.65,.28),("hide",(.22,.11,.065),.08,.57),
    ("skin",(.59,.33,.21),0,.47),("hair",(.12,.065,.045),.03,.58),
    ("wind",(.24,.70,.76),.25,.22),("eye",(.83,.76,.61),0,.35)]:
    g.MATS[key]=g.make_material("Saelu / "+key,color,metal,rough,
                               (.04,.23,.27) if key=="wind" else None)
arm=g.build_armature(); arm.name="Saelu_Rig"
g.tapered_form("Fitted wind coat",[(.66,.31,.22,0),(.91,.26,.18,0),
    (1.17,.23,.16,0),(1.49,.32,.18,0),(1.63,.24,.14,0)],"blue","chest",32)
g.tapered_form("Belt",[(.99,.27,.19,0),(1.10,.25,.18,0)],"hide","pelvis")
g.torus("Belt clasp rim",(0,.19,1.05),.065,.016,"gold","pelvis","front")
g.sphere("Belt glass",(0,.20,1.05),(.045,.022,.045),"wind","pelvis")
for side,suffix in ((-1,"L"),(1,"R")):
    g.flowing_cloth_panel("Split sail tail",[(side*.13,-.13,1.01,.10),
        (side*.19,-.17,.78,.13),(side*.26,-.24,.49,.15),
        (side*.31,-.31,.30,.13)],"sail","pelvis")
    g.curved_tube("Tail piping",[(side*.20,-.13,1.01),(side*.29,-.17,.78),
        (side*.39,-.24,.49),(side*.42,-.31,.30)],.012,"gold","pelvis")
    shoulder=(side*.26,0,1.58); elbow=(side*.44,0,1.36); wrist=(side*.55,.10,1.13)
    g.segment("Sleeve",shoulder,elbow,.10,"navy","upper_arm."+suffix,.075)
    g.sphere("Wing pauldron",(side*.31,0,1.59),(.17,.19,.105),"steel","chest")
    for z in (1.57,1.61):
        g.curved_tube("Pauldron engraving",[(side*.21,.14,z),(side*.33,.19,z+.025),
                      (side*.46,.12,z)],.013,"gold","chest")
    g.segment("Bracer",elbow,wrist,.082,"steel","forearm."+suffix,.06)
    g.torus("Bracer edge",wrist,.063,.013,"gold","forearm."+suffix,"horizontal",24,8)
    g.sphere("Glove",(side*.58,.12,1.07),(.07,.09,.10),"hide","hand."+suffix)
    for finger in range(4):
        x=side*(.53+finger*.027)
        g.segment("Glove finger",(x,.19,1.07),(x,.20,1.00),.017,"hide","hand."+suffix)
    g.segment("Trouser",(side*.13,0,.79),(side*.15,0,.44),.105,"navy","thigh."+suffix,.075)
    g.sphere("Knee guard",(side*.15,.065,.44),(.085,.085,.09),"steel","shin."+suffix)
    g.segment("Boot wrap",(side*.15,0,.43),(side*.15,0,.14),.073,"hide","shin."+suffix,.055)
    for z in (.20,.29,.38):
        g.torus("Boot binding",(side*.15,0,z),.064,.011,"gold","shin."+suffix,"horizontal",20,6)
    g.sphere("Boot",(side*.15,.08,.105),(.09,.20,.105),"hide","foot."+suffix)
g.segment("Neck",(0,0,1.60),(0,0,1.78),.077,"skin","neck")
g.sculpted_head("Face",(0,.01,1.95),"skin","head")
g.sphere("Hair",(0,-.04,2.06),(.18,.15,.15),"hair","head")
g.sphere("Nose",(0,.15,1.95),(.032,.042,.045),"skin","head")
for side in (-1,1):
    eye_bone="eye.L" if side<0 else "eye.R"
    g.sphere("Eye",(side*.061,.145,1.99),(.035,.018,.019),"eye",eye_bone,18,12)
    g.sphere("Iris",(side*.061,.16,1.99),(.014,.009,.015),"wind",eye_bone,16,10)
    g.curved_tube("Upper eyelid",[(side*.028,.15,1.994),(side*.060,.164,2.011),(side*.096,.14,1.995)],.008,"hair","head",[.3,1,.3])
    g.segment("Brow",(side*.10,.15,2.03),(side*.03,.16,2.035),.012,"hair","head")
g.torus("Circlet",(0,0,2.10),.17,.018,"gold","head","horizontal",36,8)
g.sphere("Forehead glass",(0,.15,2.10),(.047,.022,.05),"wind","head")
for i in range(4):
    x=(i-1.5)*.045
    g.curved_tube("Wind crest",[(x,-.03,2.15),(x,-.12,2.31),
                  (x*1.3,-.26,2.30),(x*1.5,-.36,2.18)],.036,"sail","head",[1,1,.65,.05])
# Curved bow limbs and taut string, held in the left hand.
bone="hand.L"
x=-.58
points=[(x,-.12,.52),(x,0,.69),(x,.10,.89),(x,.12,1.08),
        (x,.10,1.30),(x,0,1.51),(x,-.12,1.71)]
g.curved_tube("Wind bow limbs",points,.035,"hide",bone,[.4,.85,1,1,1,.85,.4])
g.curved_tube("Brass bow edge",[(p[0]-.025,p[1],p[2]) for p in points],.012,"gold",bone)
g.segment("Taut bowstring",points[0],points[-1],.009,"sail",bone)
for z in (.99,1.04,1.10,1.16):
    g.torus("Grip wrap",(x,.12,z),.038,.009,"gold",bone,"horizontal",20,6)
for z in (.53,1.70):
    g.sphere("Bow wind crystal",(x,-.12,z),(.045,.045,.075),"wind",bone)
g.segment("Quiver",(.21,-.22,.85),(-.24,-.22,1.63),.075,"hide","chest",.09)
for i in range(4):
    ax=-.22+i*.045
    g.segment("Arrow shaft",(ax,-.23,1.55),(ax-.12,-.23,1.86+i*.035),.011,"gold","chest")
    g.sphere("Arrow fletching",(ax-.10,-.23,1.82+i*.035),(.033,.018,.08),"sail","chest")
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name="Saelu_SkinnedMesh"
arm.animation_data_create()
names=("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")
neutral={n:(0,0,0) for n in names}
def blink(frames):
    for side in ("L","R"):
        eye=arm.pose.bones["eye."+side]
        for frame,opening in frames:
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
        eye.scale=(1,1,1)
idle=bpy.data.actions.new("Saelu_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"chest":(.018,0,0),"head":(0,0,.03)}),
                   (41,neutral),(61,{"chest":(-.018,0,0)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
blink(((1,1),(27,1),(29,.07),(31,1),(62,1),(64,.07),(66,1),(81,1)))
attack=bpy.data.actions.new("Saelu_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(9,{"upper_arm.L":(0,.55,0),"forearm.L":(0,.2,0),"upper_arm.R":(0,.35,0)}),
                   (17,{"upper_arm.L":(0,.9,0),"forearm.R":(0,-.65,0),"chest":(0,0,-.15)}),
                   (24,{"upper_arm.L":(0,.9,0),"upper_arm.R":(0,-.4,0)}),(40,neutral)]:
    g.key_pose(arm,frame,pose)
blink(((1,1),(18,1),(20,.07),(22,1),(40,1)))
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"saelu-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"saelu-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("SAELU_FBX_READY")
