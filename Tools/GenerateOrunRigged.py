"""Generate Orun's original shell guardian, with a skinned rig and animations."""
import os
import sys
import math
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source = os.path.join(root, "Assets", "Art", "Characters", "Orun")
models = os.path.join(root, "Assets", "Resources", "Characters", "Models")
os.makedirs(source, exist_ok=True)
os.makedirs(models, exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version = 0
for key, color, metal, rough in [
    ("shell", (.56,.36,.23), .32,.35), ("edge", (.82,.62,.37), .64,.26),
    ("dark", (.105,.15,.16), .32,.48), ("cloth", (.22,.30,.27), .05,.66),
    ("leather", (.28,.15,.085), .08,.56), ("skin", (.47,.27,.18), 0,.48),
    ("hair", (.19,.15,.13), .02,.62), ("pearl", (.30,.76,.68), .25,.22),
    ("eye", (.82,.76,.60), 0,.35)]:
    g.MATS[key] = g.make_material("Orun / " + key, color, metal, rough,
                                  (.06,.26,.21) if key == "pearl" else None)

arm = g.build_armature()
arm.name = "Orun_Rig"
g.tapered_form("Layered shell cuirass", [(.99,.27,.18,0),(1.20,.37,.22,0),
    (1.48,.39,.22,0),(1.63,.26,.16,0)], "shell", "chest", 32)
g.tapered_form("Woven undercoat", [(.43,.34,.23,-.02),(.66,.32,.21,0),
    (.94,.26,.18,0),(1.11,.26,.18,0)], "cloth", "pelvis", 32)
g.tapered_form("Leather belt", [(.93,.28,.19,0),(1.06,.28,.19,0)], "leather", "pelvis")
g.torus("Belt trim",(0,0,1.05),.25,.018,"edge","pelvis","horizontal")
g.sphere("Belt pearl",(0,.20,1.0),(.065,.025,.06),"pearl","pelvis")
# The back faces the battle camera. Layer the shell into overlapping plates
# with a raised central ridge and a brass seam on each plate.
for row in range(4):
    z=1.18+row*.105
    width=.24+row*.032
    y=-.205-row*.009
    def plate(u,t):
        x=u*width*(1-.12*t)
        depth=y-.055*(1-u*u)-.008*t
        height=z+.065-.09*t + (1-u*u)*(.035-.075*t)
        return (x,depth,height)
    verts=[plate(2*i/24-1,j/8) for j in range(9) for i in range(25)]
    faces=[(j*25+i,j*25+i+1,(j+1)*25+i+1,(j+1)*25+i)
           for j in range(8) for i in range(24)]
    g.mesh_object("Orun | curved dorsal shell %d"%row,verts,faces,"shell","chest")
    g.curved_tube("Orun | dorsal brass seam %d"%row,
                  [plate(2*i/16-1,1) for i in range(17)],.012,"edge","chest")
    for side in (-1,1):
        x,depth,h=plate(side*.85,.35)
        g.sphere("Orun | plate rivet",(x,depth-.009,h),(.020,.012,.020),"edge","chest",12,8)
g.torus("Orun | dorsal pearl setting",(0,-.29,1.48),.083,.016,"edge","chest","front",32,8)
g.sphere("Orun | dorsal pearl",(0,-.30,1.48),(.060,.034,.060),"pearl","chest",20,12)
for side in (-1,1):
    g.curved_tube("Orun | undercoat back seam",[(side*.19,-.17,.97),(side*.23,-.20,.77),
                  (side*.27,-.22,.56),(side*.29,-.22,.45)],.014,"edge","pelvis",[.4,.8,1,.2])
for side, suffix in ((-1,"L"),(1,"R")):
    shoulder=(side*.27,0,1.59); elbow=(side*.45,0,1.38); wrist=(side*.56,.10,1.13)
    g.segment("Sleeve",shoulder,elbow,.12,"cloth","upper_arm."+suffix,.095)
    # Three overlapping, flared lamellae wrap each shoulder. The lower
    # edges follow the arm's curve and leave clearance at the elbow.
    for layer in range(3):
        z=1.66-layer*.066
        cx=side*(.30+layer*.027)
        rx=.17-layer*.009; ry=.215-layer*.010
        def lamella(a,t):
            flare=.83+.17*t
            return (cx+rx*flare*math.cos(a),ry*flare*math.sin(a),
                    z-.085*t+.035*side*math.cos(a))
        verts=[lamella(math.tau*i/32,j/4) for j in range(5) for i in range(32)]
        faces=[(j*32+i,j*32+(i+1)%32,(j+1)*32+(i+1)%32,(j+1)*32+i)
               for j in range(4) for i in range(32)]
        g.mesh_object("Orun | shoulder lamella %d"%layer,verts,faces,"shell","chest")
        edge=[lamella(math.tau*i/32,1) for i in range(33)]
        g.curved_tube("Orun | shoulder rim",edge,.009,"edge","chest")
        for a in (math.pi*.5,math.pi*1.5):
            x,y,h=lamella(a,.7)
            g.sphere("Orun | shoulder stud",(x,y+math.copysign(.006,y),h),
                     (.018,.012,.018),"edge","chest",12,8)
    g.segment("Arm guard",elbow,wrist,.105,"shell","forearm."+suffix,.07)
    g.torus("Bracer trim",wrist,.072,.014,"edge","forearm."+suffix,"horizontal",24,8)
    g.sphere("Glove",(side*.58,.12,1.07),(.078,.10,.11),"leather","hand."+suffix)
    for finger in range(4):
        x=side*(.53+finger*.032)
        g.segment("Glove finger",(x,.18,1.07),(x,.19,.99),.019,"leather","hand."+suffix)
    g.segment("Leg",(side*.14,0,.78),(side*.16,0,.44),.105,"dark","thigh."+suffix,.075)
    g.sphere("Knee shell",(side*.16,.07,.44),(.115,.10,.10),"shell","shin."+suffix)
    g.segment("Greave",(side*.16,0,.43),(side*.16,0,.14),.085,"shell","shin."+suffix,.06)
    g.sphere("Boot",(side*.16,.075,.105),(.10,.20,.105),"leather","foot."+suffix)
    for z in (1.24,1.34,1.44):
        g.sphere("Cuirass rivet",(side*.24,.205,z),(.022,.016,.022),"edge","chest",12,8)
    g.curved_tube("Cuirass rib",[(side*.035,.23,1.17),(side*.13,.24,1.31),
                  (side*.23,.20,1.49)],.017,"edge","chest")
g.segment("Neck",(0,0,1.60),(0,0,1.78),.085,"skin","neck")
g.sculpted_head("Orun | face",(0,.01,1.95),"skin","head")
g.sphere("Hair crown",(0,-.045,2.08),(.19,.16,.15),"hair","head")
for i in range(9):
    x=(i-4)*.037
    g.curved_tube("Orun | swept hair ridge %d"%i,
                  [(x*.55,-.07,2.20),(x,-.18,2.10),(x*.93,-.17,1.96)],
                  .012,"hair","head",[.2,1,.15])
g.sphere("Nose bridge",(0,.15,1.975),(.022,.028,.05),"skin","head")
g.sphere("Nose tip",(0,.173,1.948),(.031,.028,.026),"skin","head")
g.sphere("Beard",(0,.10,1.81),(.12,.075,.13),"hair","head")
for side in (-1,1):
    eye_bone="eye."+("L" if side<0 else "R")
    g.sphere("Eye",(side*.064,.145,1.99),(.030,.016,.017),"eye",eye_bone,18,12)
    g.sphere("Iris",(side*.064,.160,1.99),(.015,.009,.016),"dark",eye_bone,16,10)
    g.curved_tube("Upper lid",[(side*.035,.148,1.99),(side*.064,.163,2.007),
                  (side*.094,.144,1.99)],.006,"hair",eye_bone,[.1,1,.1])
    g.segment("Brow",(side*.10,.15,2.035),(side*.027,.16,2.04),.012,"hair","head")
    g.curved_tube("Beard strand",[(side*.055,.16,1.85),(side*.05,.17,1.78),
                  (side*.025,.13,1.71)],.014,"hair","head",[1,1,.1])
# A convex shell shield follows the left hand during the defensive animation.
bone="hand.L"
center=(-.64,.23,1.31)
g.sphere("Convex shell shield",center,(.39,.11,.55),"shell",bone,40,26)
for i in range(9):
    angle=math.pi*(i/8)
    x=-.64+math.cos(angle)*.35
    z=1.31+math.sin(angle)*.49
    g.curved_tube("Shield radial rib",[(-.64,.35,1.28),
        ((x-.64)/2,.35,(z+1.28)/2),(x,.27,z)],.016,"edge",bone,[.6,1,.45])
g.torus("Shield boss rim",(-.64,.35,1.29),.105,.023,"edge",bone,"front",32,8)
g.sphere("Shield pearl",(-.64,.36,1.29),(.08,.035,.08),"pearl",bone)
# Raised concentric rings and engraved radial ribs make the shield legible
# from both sides as the guardian turns through a defensive pose.
for radius in (.20,.31):
    points=[]
    for i in range(65):
        a=math.tau*i/64
        x=radius*math.cos(a); z=radius*1.36*math.sin(a)
        y=.23+.11*math.sqrt(max(0,1-(x/.39)**2-(z/.55)**2))
        points.append((-.64+x,y+.006,1.31+z))
    g.curved_tube("Orun | shield chased ring",points,.009,"edge",bone)
for i in range(16):
    a=math.tau*i/16
    x=.36*math.cos(a); z=.50*math.sin(a)
    g.sphere("Orun | shield rim rivet",(-.64+x,.282,1.31+z),
             (.022,.014,.022),"edge",bone,12,8)
    points=[]
    for t in (.36,.52,.72,.90):
        px=x*t; pz=z*t
        y=.23+.11*math.sqrt(max(0,1-(px/.39)**2-(pz/.55)**2))
        points.append((-.64+px,y+.008,1.31+pz))
    g.curved_tube("Orun | shield fluting",points,.009,"dark",bone,[.3,1,1,.2])
# The rear of the shield is visible from the combat camera as well.
for side in (-1,1):
    for j in range(4):
        x=side*(.055+j*.075)
        points=[]
        for k in range(9):
            t=k/8
            px=x*(.55+.45*t); pz=-.39+.78*t
            y=.23-.11*math.sqrt(max(0,1-(px/.39)**2-(pz/.55)**2))
            points.append((-.64+px,y-.006,1.31+pz))
        g.curved_tube("Orun | inner shield rib",points,.010,"edge",bone)
parts=[obj for obj in bpy.context.scene.objects if obj.type=="MESH"]
g.attach_rig(arm,parts)
g.join_skin_meshes(parts).name="Orun_SkinnedMesh"
arm.animation_data_create()
names=("chest","head","upper_arm.L","forearm.L","upper_arm.R","forearm.R")
neutral={name:(0,0,0) for name in names}
idle=bpy.data.actions.new("Orun_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"chest":(.018,0,0),"head":(0,0,.035)}),
                   (41,neutral),(61,{"chest":(-.018,0,0)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
for side in ("L","R"):
    eye=arm.pose.bones["eye."+side]
    for frame,opening in ((1,1),(34,1),(36,.07),(38,1),(71,1),(73,.07),(75,1),(81,1)):
        eye.scale=(1,opening,1)
        eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
    eye.scale=(1,1,1)
guard=bpy.data.actions.new("Orun_Guard"); guard.use_fake_user=True; arm.animation_data.action=guard
for frame,pose in [(1,neutral),(10,{"upper_arm.L":(0,.55,-.28),"forearm.L":(0,.42,0),
                                     "chest":(0,0,-.12)}),
                   (19,{"upper_arm.L":(0,.72,-.25),"forearm.L":(0,.38,0),"chest":(.08,0,-.15)}),
                   (29,{"upper_arm.L":(0,.28,-.12)}),(40,neutral)]:
    g.key_pose(arm,frame,pose)
for side in ("L","R"):
    eye=arm.pose.bones["eye."+side]
    for frame,opening in ((1,1),(19,1),(21,.07),(23,1),(40,1)):
        eye.scale=(1,opening,1)
        eye.keyframe_insert(data_path="scale",frame=frame,group=eye.name)
    eye.scale=(1,1,1)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"orun-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"orun-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("ORUN_FBX_READY")
