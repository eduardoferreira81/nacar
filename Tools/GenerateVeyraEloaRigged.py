"""Generate original skinned Veyra and Eloa models and their action clips."""
import os
import sys
import math
import bpy
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
models=os.path.join(root,"Assets","Resources","Characters","Models")

def build(name):
    g.reset_scene()
    bpy.context.preferences.filepaths.save_version=0
    v=name=="Veyra"
    source=os.path.join(root,"Assets","Art","Characters",name)
    os.makedirs(source,exist_ok=True)
    palette=[
        ("cloth",(.055,.23,.37) if v else (.25,.13,.42),.12,.51),
        ("light",(.24,.58,.70) if v else (.55,.38,.77),.16,.43),
        ("linen",(.72,.78,.72) if v else (.76,.70,.60),.03,.63),
        ("metal",(.45,.60,.63) if v else (.71,.46,.24),.68,.27),
        ("dark",(.07,.13,.18),.15,.50),("hide",(.23,.12,.075),.08,.57),
        ("skin",(.35,.19,.13) if v else (.64,.36,.23),0,.47),
        ("hair",(.12,.10,.20) if v else (.20,.075,.07),.04,.56),
        ("glass",(.22,.75,.84) if v else (.63,.38,.92),.30,.20),
        ("eye",(.84,.77,.63),0,.36)]
    for key,color,metal,rough in palette:
        g.MATS[key]=g.make_material(name+" / "+key,color,metal,rough,
            tuple(c*.28 for c in color) if key=="glass" else None)
    arm=g.build_armature(); arm.name=name+"_Rig"
    g.tapered_form("Fitted bodice",[(1.02,.23,.16,0),(1.25,.27,.17,0),
                   (1.49,.31,.18,0),(1.63,.23,.14,0)],"cloth","chest")
    g.tapered_form("Waist",[(.84,.30,.20,0),(1.05,.23,.16,0)],"dark","pelvis")
    g.torus("Belt rim",(0,0,1.04),.235,.023,"metal","pelvis","horizontal")
    g.sphere("Belt gem",(0,.18,1.04),(.055,.026,.065),"glass","pelvis")
    if v:
        g.tapered_form("Mist robe",[(.24,.43,.30,0),(.48,.38,.26,0),
                       (.77,.32,.22,0),(1.03,.23,.16,0)],"cloth","pelvis",40)
        g.flowing_cloth_panel("Ivory stole",[(0,.17,1.50,.07),(0,.19,1.19,.09),
            (0,.22,.91,.11),(0,.27,.55,.13),(0,.30,.27,.15)],"linen","pelvis")
        g.flowing_cloth_panel("Mist mantle",[(0,-.15,1.62,.30),(0,-.23,1.34,.39),
            (0,-.30,.98,.47),(0,-.35,.61,.53)],"light","chest")
    else:
        g.tapered_form("Short glassworker coat",[(.64,.33,.22,0),(.84,.29,.19,0),
                       (1.05,.23,.16,0)],"light","pelvis")
        for side in (-1,1):
            g.flowing_cloth_panel("Split coat",[(side*.15,-.14,1.01,.09),
                (side*.22,-.19,.80,.12),(side*.31,-.23,.51,.13)],"cloth","pelvis")
    for side,suffix in ((-1,"L"),(1,"R")):
        g.curved_tube("Bodice embroidery",[(side*.04,.17,1.16),(side*.13,.19,1.33),
                      (side*.22,.15,1.52)],.012,"metal","chest")
        g.segment("Sleeve",(side*.26,0,1.58),(side*.44,0,1.36),.11,"cloth","upper_arm."+suffix,.08)
        g.sphere("Glass shoulder",(side*.30,0,1.59),(.16,.19,.105),"light","chest")
        for j in range(3):
            z=1.56+j*.045
            g.curved_tube("Shoulder line",[(side*.20,.14,z),(side*.32,.19,z+.025),
                          (side*.44,.11,z)],.011,"metal","chest")
        g.segment("Cuff",(side*.44,0,1.36),(side*.55,.10,1.13),.085,"light","forearm."+suffix,.06)
        g.torus("Cuff rim",(side*.55,.10,1.13),.065,.013,"metal","forearm."+suffix,"horizontal")
        g.sphere("Glove",(side*.58,.12,1.07),(.072,.095,.10),"hide","hand."+suffix)
        g.segment("Leg",(side*.14,0,.79),(side*.15,0,.44),.10,"dark","thigh."+suffix,.075)
        g.segment("Boot",(side*.15,0,.43),(side*.15,0,.14),.074,"hide","shin."+suffix,.055)
        g.sphere("Foot",(side*.15,.08,.105),(.09,.19,.105),"hide","foot."+suffix)
        g.torus("Boot trim",(side*.15,0,.39),.068,.014,"metal","shin."+suffix,"horizontal")
    g.segment("Neck",(0,0,1.60),(0,0,1.78),.077,"skin","neck")
    g.sculpted_head(name+" | face",(0,.01,1.95),"skin","head")
    g.sphere("Hair crown",(0,-.04,2.07),(.18,.15,.15),"hair","head")
    g.sphere("Nose bridge",(0,.15,1.975),(.017,.022,.044),"skin","head")
    g.sphere("Nose tip",(0,.17,1.95),(.023,.023,.022),"skin","head")
    g.curved_tube("Lips",[(-.030,.14,1.89),(0,.152,1.884),(.030,.14,1.89)],.006,"hide","head",[.1,1,.1])
    for side in (-1,1):
        eye_bone="eye."+("L" if side<0 else "R")
        g.sphere("Eye",(side*.061,.145,1.99),(.030,.016,.017),"eye",eye_bone,18,12)
        g.sphere("Iris",(side*.061,.16,1.99),(.014,.009,.015),"glass","head")
        g.segment("Brow",(side*.10,.15,2.03),(side*.03,.16,2.035),.012,"hair","head")
        g.sphere("Earring",(side*.17,.03,1.87),(.032,.03,.058),"metal","head")
        for i in range(3):
            x=side*(.09+i*.04)
            g.curved_tube("Hair strand",[(x,-.07,2.12),(x*1.3,-.16,1.99),
                (x*1.4,-.19,1.79),(x*1.6,-.16,1.54 if v else 1.73)],
                .035,"hair","head",[.7,1,.8,.08])
    if v:
        bone="hand.R"
        g.segment("Mist spindle",(.61,.14,.30),(.61,.14,2.20),.035,"hide",bone)
        for z in (.37,1.05,1.19,2.13):
            g.torus("Spindle trim",(.61,.14,z),.043,.012,"metal",bone,"horizontal")
        g.torus("Spindle ring",(.61,.14,2.27),.19,.027,"metal",bone,"front")
        g.sphere("Mist pearl",(.61,.14,2.27),(.10,.08,.13),"glass",bone)
    else:
        bone="hand.L"
        g.torus("Prism frame",(-.66,.15,1.39),.21,.026,"metal",bone,"front")
        g.sphere("Prism lens",(-.66,.15,1.39),(.14,.055,.14),"glass",bone)
        for i in range(6):
            a=math.tau*i/6
            g.sphere("Prism facet",(-.66+math.cos(a)*.21,.15,1.39+math.sin(a)*.21),
                     (.035,.035,.055),"glass",bone,12,8)
        g.torus("Skyglass circlet",(0,0,2.10),.17,.018,"metal","head","horizontal")
    parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
    g.attach_rig(arm,parts); g.join_skin_meshes(parts).name=name+"_SkinnedMesh"
    arm.animation_data_create()
    names=("chest","head","upper_arm.L","forearm.L","upper_arm.R","forearm.R")
    neutral={n:(0,0,0) for n in names}
    idle=bpy.data.actions.new(name+"_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
    for frame,pose in [(1,neutral),(21,{"chest":(.018,0,0),"head":(0,0,.03)}),
                       (41,neutral),(61,{"chest":(-.018,0,0)}),(81,neutral)]:
        g.key_pose(arm,frame,pose)
    for side in ("L","R"):
        eye=arm.pose.bones["eye."+side]
        for frame,opening in ((1,1),(28,1),(30,.07),(32,1),(40,1),(63,1),(65,.07),(67,1),(81,1)):
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
        eye.scale=(1,1,1)
    action=bpy.data.actions.new(name+("_Cast" if v else "_Attack"))
    action.use_fake_user=True; arm.animation_data.action=action
    hand="R" if v else "L"
    for frame,pose in [(1,neutral),(10,{"upper_arm."+hand:(0,.55,0),"chest":(0,0,-.1)}),
        (18,{"upper_arm."+hand:(0,.95,-.15),"forearm."+hand:(0,-.4,0),"chest":(.1,0,.12)}),
        (28,{"upper_arm."+hand:(0,.35,0)}),(40,neutral)]:
        g.key_pose(arm,frame,pose)
    for side in ("L","R"):
        eye=arm.pose.bones["eye."+side]
        for frame,opening in ((1,1),(19,1),(21,.07),(23,1),(40,1)):
            eye.scale=(1,opening,1)
            eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
        eye.scale=(1,1,1)
    arm.animation_data.action=idle
    bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
    stem=name.lower()+"-rigged-v01"
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,name.lower()+"-rigged-source-v01.blend"))
    bpy.ops.export_scene.fbx(filepath=os.path.join(models,stem+".fbx"),
        object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
        use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
        bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
    print(name.upper()+"_FBX_READY")

for character in ("Veyra","Eloa"):
    build(character)
