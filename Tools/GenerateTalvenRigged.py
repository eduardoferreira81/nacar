"""Build the original bell weaver Talven, including idle and strike animations."""
import os
import sys
import math
import bpy

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Characters","Talven")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ("navy",(.12,.08,.19),.18,.48),("blue",(.38,.19,.32),.18,.46),
    ("sail",(.74,.53,.35),.02,.66),("steel",(.44,.58,.62),.75,.27),
    ("gold",(.74,.48,.22),.65,.28),("hide",(.22,.11,.065),.08,.57),
    ("skin",(.59,.33,.21),0,.47),("hair",(.12,.065,.045),.03,.58),
    ("wind",(.98,.46,.18),.25,.22),("eye",(.83,.76,.61),0,.35)]:
    g.MATS[key]=g.make_material("Talven / "+key,color,metal,rough,
                               (.04,.23,.27) if key=="wind" else None)
arm=g.build_armature(); arm.name="Talven_Rig"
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
    g.sphere("Eye",(side*.061,.145,1.99),(.035,.018,.019),"eye","head",18,12)
    g.sphere("Iris",(side*.061,.16,1.99),(.014,.009,.015),"wind","head",16,10)
    g.segment("Brow",(side*.10,.15,2.03),(side*.03,.16,2.035),.012,"hair","head")
g.torus("Woven circlet",(0,0,2.10),.17,.018,"gold","head","horizontal",36,8)
g.sphere("Circlet amethyst",(0,.15,2.10),(.047,.022,.05),"wind","head")
# Braided hair and a small tied knot frame the face.
g.sphere("Hair knot",(0,-.16,2.06),(.115,.12,.13),"hair","head")
for side in (-1,1):
    for j in range(3):
        x=side*(.12+j*.018)
        g.curved_tube("Braided strand",[(x,0,2.10),(x*1.15,-.12,2.02),
            (x,-.17,1.87),(x*.85,-.18,1.73)],.025,"hair","head",[1,1,.8,.2])
    g.torus("Braid clasp",(side*.11,-.18,1.77),.025,.009,"gold","head","horizontal",20,6)
# A broad, asymmetric forge axe with a crescent cutting edge.
bone="hand.R"
g.segment("Axe haft",(.59,.12,.48),(.68,.15,1.95),.042,"hide",bone)
for z in (.55,.75,.95,1.45,1.65,1.88):
    g.torus("Haft binding",(.61+(z-.55)*.06,.13,z),.05,.014,"gold",bone,"horizontal",20,6)
g.sphere("Axe socket",(.68,.15,1.88),(.14,.11,.17),"steel",bone)
g.segment("Counterweight",(.68,.15,1.88),(.96,.15,1.88),.085,"gold",bone,.02,8)
verts=[]; faces=[]
for i in range(17):
    angle=-1.05+i*2.1/16
    for radius,depth in ((.20,.15),(.39,.19),(.48,.15),(.39,.11)):
        verts.append((.66-radius*math.cos(angle),depth,1.88+radius*math.sin(angle)))
for i in range(16):
    for j in range(4):
        a=i*4+j; b=i*4+(j+1)%4
        faces.append((a,b,b+4,a+4))
faces.extend([(0,1,2,3),(64,67,66,65)])
g.mesh_object("Forged crescent blade",verts,faces,"steel",bone,False)
for i in range(12):
    a=-1.05+i*2.1/12
    b=-1.05+(i+1)*2.1/12
    def edge(t,r):
        return (.66-r*math.cos(t),.15,1.88+r*math.sin(t))
    g.segment("Forged crescent edge",edge(a,.47),edge(b,.47),.035,"steel",bone,.035,8)
    g.segment("Axe rib",edge(a,.13),edge(a,.45),.026,"gold",bone,.018,8)
g.sphere("Forge ember",(.68,.25,1.88),(.068,.04,.08),"wind",bone)
g.sphere("Haft pommel",(.59,.12,.47),(.075,.075,.09),"gold",bone)
# A folded lens mantle with etched edges.
for side in (-1,1):
    g.flowing_cloth_panel("Lens mantle",[(side*.15,-.12,1.60,.09),
        (side*.29,-.18,1.38,.14),(side*.36,-.25,1.08,.13),
        (side*.43,-.30,.86,.025)],"sail","chest")
    g.curved_tube("Mantle edge",[(side*.23,-.12,1.60),(side*.43,-.18,1.38),
        (side*.49,-.25,1.08),(side*.45,-.30,.86)],.012,"gold","chest")
# Fine embroidery and a distinct facial silhouette.
for side in (-1,1):
    g.sphere("Ear",(side*.16,0,1.94),(.042,.055,.077),"skin","head")
    g.sphere("Cheek",(side*.085,.112,1.94),(.069,.043,.058),"skin","head")
    g.torus("Earring",(side*.18,.01,1.84),.055,.012,"gold","head","front",24,8)
    g.curved_tube("Lid",[(side*.028,.157,1.998),(side*.061,.163,2.01),
        (side*.099,.15,1.998)],.009,"hair","head")
    for j in range(3):
        g.curved_tube("Coat embroidery",[(side*(.03+j*.055),.17,1.18),
            (side*(.055+j*.055),.18,1.34),(side*(.08+j*.055),.16,1.49)],.009,"gold","chest")
g.curved_tube("Mouth",[(-.05,.144,1.89),(0,.155,1.881),(.05,.144,1.89)],.009,"hair","head")
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name="Talven_SkinnedMesh"
arm.animation_data_create()
names=("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")
neutral={n:(0,0,0) for n in names}
idle=bpy.data.actions.new("Talven_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"chest":(.018,0,0),"head":(0,0,.03)}),
                   (41,neutral),(61,{"chest":(-.018,0,0)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
attack=bpy.data.actions.new("Talven_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(10,{"upper_arm.R":(0,.7,0),"forearm.R":(0,.4,0),"chest":(.08,0,0)}),
                   (18,{"upper_arm.R":(0,1.0,-.15),"forearm.R":(0,-.35,0),"head":(-.08,0,0)}),
                   (28,{"upper_arm.R":(0,.55,0)}),(40,neutral)]:
    g.key_pose(arm,frame,pose)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"talven-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"talven-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("TALVEN_FBX_READY")
