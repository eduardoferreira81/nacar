"""Build an original ion manta with articulated fins and export its Unity rig."""
import bpy, math, os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g
root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Enemies","IonManta")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ("back",(.12,.24,.34),.42,.32),("belly",(.56,.70,.72),.18,.42),
    ("rim",(.65,.43,.20),.68,.28),("fin",(.12,.49,.55),.24,.35),
    ("ion",(.24,.78,.95),.20,.21)]:
    g.MATS[key]=g.make_material("Ion manta / "+key,color,metal,rough,
                               (.04,.31,.49) if key=="ion" else None)
data=bpy.data.armatures.new("Ion manta skeleton")
arm=bpy.data.objects.new("IonManta_Rig",data)
bpy.context.collection.objects.link(arm)
bpy.context.view_layer.objects.active=arm
arm.select_set(True)
bpy.ops.object.mode_set(mode="EDIT")
def bone(name,head,tail,parent=None):
    b=data.edit_bones.new(name); b.head=head; b.tail=tail
    if parent: b.parent=data.edit_bones[parent]
bone("root",(0,0,0),(0,0,.3))
bone("body",(0,0,.85),(0,.45,.85),"root")
for side,suffix in ((-1,"L"),(1,"R")):
    bone("fin."+suffix,(side*.28,0,.86),(side*1.0,0,.83),"body")
    bone("tip."+suffix,(side*1.0,0,.83),(side*1.55,-.25,.65),"fin."+suffix)
bone("tail",(0,-.35,.82),(0,-1.1,.70),"body")
bone("tail_tip",(0,-1.1,.70),(0,-1.8,.85),"tail")
bpy.ops.object.mode_set(mode="OBJECT")
g.sphere("Manta dorsal body",(0,0,.88),(.39,.64,.20),"back","body",32,18)
g.sphere("Manta ventral body",(0,.05,.78),(.33,.54,.13),"belly","body")
g.sphere("Ion core housing",(0,.12,1.04),(.18,.28,.09),"rim","body")
g.sphere("Ion core",(0,.12,1.10),(.11,.19,.065),"ion","body")
for side,suffix in ((-1,"L"),(1,"R")):
    # Closed tapered wings with a curved leading edge, each bound to a joint.
    for label,rows,weight in [
        ("Inner fin",[(.22,.43,-.45,.88),(.55,.46,-.58,.91),(1.02,.21,-.64,.83)],"fin."+suffix),
        ("Outer fin",[(.98,.22,-.64,.83),(1.30,-.02,-.59,.76),(1.62,-.38,-.40,.63)],"tip."+suffix)]:
        verts=[]; faces=[]
        for x,front,back,z in rows:
            verts.extend([(side*x,front,z),(side*x,(front+back)*.5,z+.055),
                          (side*x,back,z),(side*x,(front+back)*.5,z-.035)])
        for row in range(len(rows)-1):
            for j in range(4):
                a=row*4+j; b=row*4+(j+1)%4
                faces.append((a,b,b+4,a+4) if side>0 else (a+4,b+4,b,a))
        faces.extend([(3,2,1,0),(8,9,10,11)])
        g.mesh_object(label,verts,faces,"fin",weight)
    g.curved_tube("Leading edge",[(side*.24,.43,.9),(side*.55,.46,.93),
        (side*1.02,.21,.85)],.026,"rim","fin."+suffix,[1,1,.65])
    g.curved_tube("Outer edge",[(side*.98,.22,.85),(side*1.3,-.02,.78),
        (side*1.62,-.38,.64)],.018,"rim","tip."+suffix,[1,.8,.1])
    for i in range(4):
        x=.40+i*.14
        g.curved_tube("Ion fin ray",[(side*x,.30-i*.055,.94-i*.02),
            (side*(x+.08),-.08,.95-i*.025),(side*(x+.14),-.48,.88-i*.025)],
            .012,"ion","fin."+suffix,[.6,1,.1])
    g.sphere("Eye",(side*.25,.47,.93),(.065,.06,.055),"ion","body")
    g.curved_tube("Cephalic lobe",[(side*.19,.39,.87),(side*.27,.63,.84),
        (side*.22,.79,.79)],.065,"belly","body",[1,.75,.15])
g.curved_tube("Tail base",[(0,-.38,.84),(0,-.77,.76),(0,-1.13,.70)],.08,"back","tail",[1,.65,.42])
g.curved_tube("Tail filament",[(0,-1.10,.70),(.10,-1.48,.74),(.19,-1.84,.91)],.04,"fin","tail_tip",[1,.6,.05])
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts); g.join_skin_meshes(parts).name="IonManta_SkinnedMesh"
arm.animation_data_create()
neutral={n:(0,0,0) for n in ("fin.L","fin.R","tip.L","tip.R","tail","tail_tip")}
idle=bpy.data.actions.new("IonManta_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"fin.L":(0,.22,0),"fin.R":(0,-.22,0),"tail":(0,0,.08)}),
                   (41,neutral),(61,{"fin.L":(0,-.18,0),"fin.R":(0,.18,0),"tail":(0,0,-.08)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
attack=bpy.data.actions.new("IonManta_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(10,{"fin.L":(0,.42,0),"fin.R":(0,-.42,0)}),
                   (18,{"fin.L":(0,-.48,0),"fin.R":(0,.48,0),"tail":(.2,0,0)}),
                   (30,neutral)]:
    g.key_pose(arm,frame,pose)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"ion-manta-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"ion-manta-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("ION_MANTA_FBX_READY")
