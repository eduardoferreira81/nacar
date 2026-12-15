"""Original storm conductor with an ion crown and a resonant staff."""
import os
import sys
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Enemies","StormConductor")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,col,metal,rough in [
    ("kelp",(.12,.13,.27),.05,.7),("hide",(.21,.14,.21),.1,.53),
    ("shell",(.46,.51,.72),.23,.32),("edge",(.72,.50,.24),.66,.29),
    ("dark",(.055,.10,.12),.32,.38),("light",(.46,.65,.98),.22,.25)]:
    g.MATS[key]=g.make_material("Storm conductor / "+key,col,metal,rough,
                               (.07,.13,.38) if key=="light" else None)
arm=g.build_armature()
arm.name="StormConductor_Rig"
g.tapered_form("Narrow lacquer cuirass",[(.76,.27,.19,0),(1.02,.25,.17,0),
    (1.36,.32,.20,0),(1.59,.26,.15,0)],"kelp","chest",24)
g.tapered_form("Shell breast scales",[(1.12,.17,.04,.17),(1.36,.24,.06,.18),
    (1.53,.16,.04,.15)],"shell","chest",20)
g.torus("Collar rim",(0,0,1.60),.17,.025,"edge","neck","horizontal")
g.torus("Belt",(0,0,.99),.25,.038,"hide","pelvis","horizontal")
g.sphere("Belt pearl",(0,.19,.99),(.07,.035,.07),"light","pelvis")
for side,s in ((-1,"L"),(1,"R")):
    g.segment("Tapered thigh",(side*.13,0,.79),(side*.16,0,.43),.092,"kelp","thigh."+s,.069)
    g.segment("Wrapped shin",(side*.16,0,.43),(side*.17,0,.13),.065,"hide","shin."+s,.052)
    g.sphere("Shell kneecap",(side*.16,.055,.43),(.075,.06,.09),"shell","shin."+s)
    for z in (.21,.30,.38):
        g.torus("Boot binding",(side*.17,0,z),.06,.012,"edge","shin."+s,"horizontal",20,6)
    g.sphere("Deck boot",(side*.17,.075,.10),(.085,.18,.10),"dark","foot."+s)
    g.flowing_cloth_panel("Trailing kelp mantle",[(side*.12,-.13,1.56,.10),
        (side*.21,-.19,1.22,.14),(side*.28,-.24,.84,.14),
        (side*.38,-.32,.46,.10)],"kelp","chest")
    g.curved_tube("Mantle piping",[(side*.20,-.13,1.56),(side*.33,-.19,1.22),
        (side*.41,-.24,.84),(side*.47,-.32,.46)],.015,"edge","chest")
    shoulder=(side*.26,0,1.49)
    elbow=(side*.41,0,1.27)
    wrist=(side*.51,.10,1.04)
    g.segment("Sleeve",shoulder,elbow,.085,"kelp","upper_arm."+s,.065)
    g.sphere("Overlapping shell guard",(side*.29,0,1.53),(.17,.17,.10),"shell","chest")
    g.segment("Bracer",elbow,wrist,.077,"shell","forearm."+s,.06)
    g.torus("Bracer edge",wrist,.064,.016,"edge","forearm."+s,"horizontal",24,7)
    g.sphere("Glove",(side*.54,.12,.99),(.067,.083,.10),"hide","hand."+s)
g.segment("Neck",(0,0,1.55),(0,0,1.76),.075,"dark","neck")
g.sphere("Hood",(0,-.025,1.88),(.18,.17,.23),"kelp","head",32,20)
g.sphere("Carved mask",(0,.10,1.88),(.14,.085,.19),"shell","head",24,16)
g.segment("Mask ridge",(0,.184,1.75),(0,.18,2.02),.022,"edge","head",.01,8)
for side in (-1,1):
    g.sphere("Eye slit",(side*.068,.173,1.92),(.046,.018,.025),"dark","head")
    g.sphere("Eye glow",(side*.068,.188,1.92),(.028,.01,.012),"light","head")
    g.curved_tube("Hood fin",[(side*.13,0,1.99),(side*.23,-.04,2.11),
        (side*.28,-.12,2.13)],.046,"shell","head",[1,.6,.03])
# A ringed resonator on a segmented staff, carried in the right hand.
bone="hand.R"; x=.57; y=.12
g.segment("Resonator staff",(x,y,.12),(x,y,2.16),.041,"hide",bone)
for z in (.18,.38,.88,1.10,1.32,1.92,2.10):
    g.torus("Conductive collar",(x,y,z),.052,.014,"edge",bone,"horizontal",24,7)
g.torus("Outer ion crown",(x,y,2.32),.27,.028,"edge",bone,"front",48,9)
g.torus("Inner ion crown",(x,y,2.32),.19,.018,"shell",bone,"front",40,8)
g.sphere("Suspended ion core",(x,y,2.32),(.10,.10,.13),"light",bone)
for side in (-1,1):
    g.curved_tube("Crown prong",[(x+side*.20,y,2.18),(x+side*.30,y,2.37),
        (x+side*.22,y,2.57)],.035,"shell",bone,[1,.7,.03])
for side in (-1,1):
    g.torus("Temple coil",(side*.16,0,1.95),.09,.017,"edge","head","side",24,7)
    g.sphere("Temple charge",(side*.19,0,1.95),(.035,.045,.045),"light","head")
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts)
g.join_skin_meshes(parts).name="StormConductor_SkinnedMesh"
arm.animation_data_create()
neutral={n:(0,0,0) for n in ("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")}
idle=bpy.data.actions.new("StormConductor_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"head":(0,0,.04),"chest":(.018,0,0)}),
                   (41,neutral),(61,{"chest":(-.018,0,0)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
attack=bpy.data.actions.new("StormConductor_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(10,{"upper_arm.R":(0,-.5,-.16),"chest":(-.04,0,.10)}),
                   (19,{"upper_arm.R":(0,.91,.18),"forearm.R":(0,.48,0),"chest":(.13,0,-.12)}),
                   (29,{"upper_arm.R":(0,.42,.10)}),(42,neutral)]:
    g.key_pose(arm,frame,pose)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"storm-conductor-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"storm-conductor-rigged-v01.fbx"),
    object_types={"ARMATURE","MESH"},axis_forward="-Z",axis_up="Y",add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("STORM_CONDUCTOR_FBX_READY")
