"""Generate Brann's original armored 3D model and two animations in Blender."""
import math
import os
import sys
import bpy
from mathutils import Vector
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as geo

ROOT=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SOURCE=os.path.join(ROOT,"Assets","Art","Characters","Brann")
MODELS=os.path.join(ROOT,"Assets","Resources","Characters","Models")
os.makedirs(SOURCE,exist_ok=True)
os.makedirs(MODELS,exist_ok=True)


def build():
    geo.reset_scene()
    for key,color,metal,rough in [
        ("iron",(.085,.10,.16),.78,.30),("steel",(.29,.32,.43),.83,.25),
        ("gold",(.72,.43,.16),.76,.28),("edge",(.93,.69,.31),.72,.24),
        ("leather",(.14,.055,.045),.12,.58),("cloth",(.28,.10,.39),.15,.53),
        ("skin",(.48,.25,.15),0,.48),("hair",(.15,.075,.065),.12,.62),
        ("violet",(.44,.19,.75),.35,.22),("eye",(.61,.48,.34),.05,.38),
        ("iris",(.09,.22,.24),.12,.27),("pupil",(.018,.014,.025),0,.3),
        ("hairlight",(.25,.12,.085),.10,.52),("lip",(.32,.13,.095),0,.55)]:
        geo.MATS[key]=geo.make_material("Brann / "+key,color,metal,rough,
            (.29,.09,.65) if key=="violet" else None)
    arm=geo.build_armature()
    arm.name="Brann_Rig"
    # Broad layered armor, with a distinct forge hammer on the right hand.
    geo.tapered_form("Forged cuirass",[(.98,.29,.19,0),(1.17,.39,.23,0),(1.48,.43,.23,0),(1.62,.30,.17,0)],"iron","chest",32)
    geo.tapered_form("Breastplate",[(1.19,.28,.07,.18),(1.39,.37,.085,.18),(1.55,.30,.06,.16)],"steel","chest",24)
    geo.tapered_form("Belt",[(.91,.31,.21,0),(1.04,.31,.21,0)],"leather","pelvis")
    geo.torus("Belt rim",(0,0,1.04),.26,.025,"gold","pelvis","horizontal")
    geo.sphere("Belt core",(0,.22,.98),(.085,.04,.085),"violet","pelvis")
    # Raised seams and inset rivets break up the broad forged surfaces.
    for side in (-1,1):
        for z in (1.22,1.34,1.46):
            geo.sphere("Cuirass rivet",(side*.265,.236,z),(.024,.018,.024),"edge","chest",12,8)
        geo.curved_tube("Cuirass filigree",[(side*.04,.262,1.22),(side*.11,.272,1.31),(side*.20,.265,1.42),(side*.24,.23,1.51)],.012,"gold","chest")
    geo.torus("Chest seal rim",(0,.271,1.40),.095,.016,"edge","chest","front",32,8)
    geo.sphere("Chest seal",(0,.274,1.40),(.069,.028,.069),"violet","chest",20,12)
    geo.tapered_form("Forge apron",[(.40,.30,.10,.15),(.67,.27,.09,.16),(.92,.24,.07,.16)],"cloth","pelvis")
    for side,suffix in ((-1,"L"),(1,"R")):
        shoulder=(side*.30,0,1.59); elbow=(side*.48,0,1.35); wrist=(side*.59,.10,1.13)
        geo.segment("Sleeve "+suffix,shoulder,elbow,.13,"cloth","upper_arm."+suffix,.10)
        geo.sphere("Shoulder plate "+suffix,(side*.35,0,1.58),(.23,.25,.16),"steel","chest")
        geo.torus("Shoulder trim "+suffix,(side*.35,0,1.56),.19,.025,"gold","chest","horizontal")
        geo.sphere("Elbow "+suffix,elbow,(.10,.10,.10),"gold","forearm."+suffix)
        geo.segment("Gauntlet "+suffix,elbow,wrist,.11,"iron","forearm."+suffix,.085)
        geo.torus("Wrist trim "+suffix,wrist,.085,.018,"edge","forearm."+suffix,"horizontal")
        geo.sphere("Glove "+suffix,(side*.61,.12,1.08),(.095,.12,.13),"leather","hand."+suffix)
        for finger in range(4):
            x=side*(.55+finger*.035)
            geo.segment("Glove finger",(x,.19,1.09),(x,.21,1.00-finger*.008),.025,"leather","hand."+suffix,.020,10)
        for z in (1.39,1.45):
            geo.sphere("Pauldron stud",(side*.48,.18,z),(.024,.018,.024),"edge","chest",12,8)
        geo.curved_tube("Pauldron crest",[(side*.22,.18,1.65),(side*.35,.245,1.69),(side*.49,.18,1.64)],.017,"gold","chest")
        hip=(side*.16,0,.79); knee=(side*.18,0,.44); ankle=(side*.18,0,.14)
        geo.segment("Leg "+suffix,hip,knee,.13,"leather","thigh."+suffix,.10)
        geo.sphere("Knee plate "+suffix,(side*.18,.07,.44),(.13,.13,.12),"steel","shin."+suffix)
        geo.segment("Greave "+suffix,knee,ankle,.105,"iron","shin."+suffix,.075)
        geo.sphere("Boot "+suffix,(side*.18,.08,.11),(.115,.23,.11),"steel","foot."+suffix)
    geo.segment("Neck",(0,0,1.59),(0,0,1.79),.11,"skin","neck")
    geo.sculpted_head("Carved face",(0,.012,1.99),"skin","head")
    geo.sphere("Hair crown",(0,-.035,2.105),(.175,.163,.115),"hair","head")
    for strand in range(-5,6):
        x=strand*.026
        geo.curved_tube("Swept hair strand",[(x,.087,2.115),(x*.90,.035,2.19),(x*.85,-.065,2.205),(x*.8,-.16,2.12)],.009,"hairlight","head",[.2,.9,.8,.1])
    geo.sphere("Beard",(0,.12,1.855),(.133,.076,.115),"hair","head")
    geo.curved_tube("Central beard braid",[(0,.175,1.87),(0,.19,1.79),(0,.18,1.71),(0,.16,1.66)],.058,"hair","head",[1,1,.65,.12])
    geo.sphere("Nose bridge",(0,.154,1.995),(.025,.032,.068),"skin","head",20,14)
    geo.sphere("Nose",(0,.175,1.958),(.039,.047,.032),"skin","head",20,14)
    geo.sphere("Moustache left",(-.067,.17,1.88),(.085,.043,.037),"hair","head")
    geo.sphere("Moustache right",(.067,.17,1.88),(.085,.043,.037),"hair","head")
    for strand in range(-3,4):
        x=strand*.035
        geo.curved_tube("Carved beard braid",[(x,.19,1.87),(x*1.04,.20,1.81),(x*.65,.19,1.74),(x*.22,.17,1.68)],.010,"hairlight","head",[.2,1,.8,.1])
    geo.torus("Beard clasp",(0,.17,1.705),.032,.009,"gold","head","horizontal",20,7)
    geo.torus("Hair band",(0,-.02,2.12),.19,.018,"gold","head","horizontal",36,8)
    for side in (-1,1):
        geo.sphere("Nose wing",(side*.033,.164,1.946),(.021,.025,.017),"skin","head",14,10)
        geo.sphere("Eye",(side*.067,.147,2.005),(.036,.019,.017),"eye","head",20,12)
        geo.sphere("Iris",(side*.065,.164,2.005),(.012,.007,.014),"iris","head",16,10)
        geo.sphere("Pupil",(side*.065,.17,2.005),(.005,.003,.009),"pupil","head",12,8)
        geo.curved_tube("Upper eyelid",[(side*.032,.15,2.006),(side*.064,.165,2.022),(side*.094,.15,2.019),(side*.105,.14,2.004)],.006,"hair","head",[.2,1,.8,.1])
        geo.curved_tube("Lower eyelid",[(side*.033,.15,2.001),(side*.067,.163,1.988),(side*.10,.144,2.001)],.006,"skin","head",[.2,1,.2])
        geo.curved_tube("Brow",[(side*.025,.158,2.038),(side*.061,.16,2.048),(side*.099,.148,2.044),(side*.126,.128,2.03)],.014,"hair","head",[.7,1,.7,.1])
        geo.sphere("Ear",(side*.157,.005,1.975),(.036,.047,.069),"skin","head",16,10)
        geo.torus("Ear cuff",(side*.17,.022,1.938),.024,.006,"gold","head","front",20,7)
    # The hammer follows the forearm, preserving a rigid grip during the swing.
    bone="hand.R"
    geo.segment("Hammer haft",(.61,.13,.71),(.61,.13,1.93),.043,"leather",bone,.035)
    for z in (.76,.89,1.72,1.85):
        geo.torus("Haft binding",(.61,.13,z),.045,.014,"gold",bone,"horizontal",24,8)
    geo.tapered_form("Hammer head",[(1.83,.30,.16,.13),(1.88,.34,.19,.13),(2.10,.34,.19,.13),(2.16,.28,.15,.13)],"steel",bone,8)
    # Shift the hammer head from the body center to the grip.
    bpy.context.view_layer.update()
    for obj in bpy.context.scene.objects:
        if obj.name.startswith("Hammer head"):
            for vertex in obj.data.vertices: vertex.co.x+=.61
    geo.sphere("Hammer core",(.61,.31,1.99),(.11,.055,.11),"violet",bone)
    geo.torus("Hammer bezel",(.61,.32,1.99),.12,.022,"edge",bone,"front",32,8)
    parts=[obj for obj in bpy.context.scene.objects if obj.type=="MESH"]
    geo.attach_rig(arm,parts)
    mesh=geo.join_skin_meshes(parts)
    mesh.name="Brann_SkinnedMesh"
    arm.animation_data_create()
    idle=bpy.data.actions.new("Brann_Idle"); idle.use_fake_user=True
    arm.animation_data.action=idle
    names=("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")
    neutral={name:(0,0,0) for name in names}
    for frame,pose in [(1,neutral),(21,{"chest":(.018,0,0),"head":(0,0,.03)}),
                       (41,neutral),(61,{"chest":(-.018,0,0),"head":(0,0,-.03)}),(81,neutral)]:
        geo.key_pose(arm,frame,pose)
    attack=bpy.data.actions.new("Brann_Attack"); attack.use_fake_user=True
    arm.animation_data.action=attack
    for frame,pose in [(1,neutral),(9,{"upper_arm.R":(0,.65,-.20),"forearm.R":(0,.48,0),"chest":(0,0,-.18)}),
                       (16,{"upper_arm.R":(0,-.95,-.14),"forearm.R":(0,-.50,0),"chest":(.14,0,.20)}),
                       (25,{"upper_arm.R":(0,-.48,0),"forearm.R":(0,-.20,0)}),(40,neutral)]:
        geo.key_pose(arm,frame,pose)
    arm.animation_data.action=idle
    bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81
    bpy.context.scene.frame_set(1)
    return arm


if __name__=="__main__":
    bpy.context.preferences.filepaths.save_version=0
    arm=build()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SOURCE,"brann-rigged-source-v01.blend"))
    bpy.ops.export_scene.fbx(filepath=os.path.join(MODELS,"brann-rigged-v01.fbx"),
        object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
        use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
    print("BRANN_FBX_READY")
