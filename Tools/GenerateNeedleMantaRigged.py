"""Generate the original crystalline Needle Manta and its articulated rig."""
import bpy, os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import GenerateEshiraRigged as g

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
source=os.path.join(root,"Assets","Art","Enemies","NeedleManta")
models=os.path.join(root,"Assets","Resources","Characters","Models")
os.makedirs(source,exist_ok=True)
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
for key,color,metal,rough in [
    ("basalt",(.16,.24,.28),.48,.30),("pearl",(.58,.68,.66),.22,.38),
    ("edge",(.72,.49,.25),.72,.25),("glass",(.20,.64,.70),.38,.22),
    ("light",(.40,.87,.81),.15,.22)]:
    g.MATS[key]=g.make_material("Needle manta / "+key,color,metal,rough,
                               (.05,.24,.20) if key=="light" else None)
data=bpy.data.armatures.new("Needle manta skeleton")
arm=bpy.data.objects.new("NeedleManta_Rig",data)
bpy.context.collection.objects.link(arm)
bpy.context.view_layer.objects.active=arm
arm.select_set(True)
bpy.ops.object.mode_set(mode="EDIT")
def bone(name,head,tail,parent=None):
    b=data.edit_bones.new(name); b.head=head; b.tail=tail
    if parent: b.parent=data.edit_bones[parent]
bone("root",(0,0,0),(0,0,.3))
bone("body",(0,0,.9),(0,.45,.9),"root")
for side,suffix in ((-1,"L"),(1,"R")):
    bone("fin."+suffix,(side*.24,.10,.9),(side*.95,-.20,.86),"body")
    bone("tip."+suffix,(side*.95,-.20,.86),(side*1.65,-.78,.69),"fin."+suffix)
bone("tail",(0,-.48,.85),(0,-1.25,.72),"body")
bone("tail_tip",(0,-1.25,.72),(0,-2.05,.88),"tail")
bpy.ops.object.mode_set(mode="OBJECT")

# Angular shell with a pointed prow and raised dorsal ridge.
verts=[(0,.91,.89),(-.32,.37,.89),(0,.36,1.19),(.32,.37,.89),
       (-.29,-.39,.83),(0,-.39,1.10),(.29,-.39,.83),
       (0,-.83,.81),(0,.25,.71),(0,-.40,.70)]
faces=[(0,1,2),(0,2,3),(1,4,5,2),(2,5,6,3),(4,7,5),(5,7,6),
       (0,8,1),(0,3,8),(1,8,9,4),(3,6,9,8),(4,9,7),(6,7,9)]
g.mesh_object("Carapaça angular",verts,faces,"basalt","body",False)
g.sphere("Ventre nacarado",(0,-.05,.78),(.24,.48,.10),"pearl","body",20,12)
g.curved_tube("Dorsal ridge",[(0,.84,.92),(0,.36,1.20),(0,-.39,1.11),(0,-.8,.84)],
              .027,"edge","body",[.1,1,.8,.1])
for i in range(3):
    y=.32-i*.28
    g.segment("Dorsal needle",(0,y,1.09-i*.035),(0,y-.19,1.47-i*.08),
              .075,"glass","body",.004,6)
    g.sphere("Dorsal light",(0,y,1.14-i*.035),(.045,.07,.045),"light","body",12,8)
for side,suffix in ((-1,"L"),(1,"R")):
    for label,rows,weight in [
        ("Inner wing",[(.22,.43,-.44,.90),(.55,.28,-.62,.91),(.98,-.03,-.74,.86)],"fin."+suffix),
        ("Spear wing",[(.95,-.01,-.74,.86),(1.30,-.36,-.89,.79),(1.70,-.87,-.89,.69)],"tip."+suffix)]:
        v=[]; f=[]
        for x,front,back,z in rows:
            v.extend([(side*x,front,z),(side*x,(front+back)*.5,z+.07),
                      (side*x,back,z),(side*x,(front+back)*.5,z-.035)])
        for row in range(len(rows)-1):
            for j in range(4):
                a=row*4+j; b=row*4+(j+1)%4
                f.extend([(a,b,b+4),(a,b+4,a+4)])
        f.extend([(3,2,1,0),(8,9,10,11)])
        g.mesh_object(label,v,f,"glass",weight,False)
    g.curved_tube("Wing blade edge",[(side*.25,.43,.91),(side*.55,.28,.93),
        (side*.98,-.03,.87)],.024,"edge","fin."+suffix,[1,.8,.7])
    g.curved_tube("Outer blade edge",[(side*.95,-.01,.88),(side*1.30,-.36,.81),
        (side*1.70,-.88,.70)],.023,"edge","tip."+suffix,[1,.75,.04])
    for i in range(4):
        x=.38+i*.16
        g.curved_tube("Wing vein",[(side*x,.34-i*.10,.94),
            (side*(x+.05),-.10-i*.10,.98-i*.018),
            (side*(x+.10),-.50-i*.07,.90-i*.018)],
            .013,"light","fin."+suffix,[.2,1,.1])
    g.sphere("Eye",(side*.22,.53,.98),(.064,.075,.052),"light","body",14,10)
    g.segment("Prow barb",(side*.12,.64,.91),(side*.20,1.04,.84),.055,"edge","body",.002,6)
g.curved_tube("Tail shaft",[(0,-.55,.84),(0,-.92,.76),(0,-1.26,.72)],.075,
              "basalt","tail",[1,.75,.5])
g.curved_tube("Tail sting",[(0,-1.24,.72),(0,-1.63,.75),(0,-2.10,.91)],.045,
              "edge","tail_tip",[1,.65,.02])
parts=[o for o in bpy.context.scene.objects if o.type=="MESH"]
g.attach_rig(arm,parts)
g.join_skin_meshes(parts).name="NeedleManta_SkinnedMesh"
arm.animation_data_create()
neutral={n:(0,0,0) for n in ("fin.L","fin.R","tip.L","tip.R","tail","tail_tip")}
idle=bpy.data.actions.new("NeedleManta_Idle"); idle.use_fake_user=True; arm.animation_data.action=idle
for frame,pose in [(1,neutral),(21,{"fin.L":(0,.20,0),"fin.R":(0,-.20,0),"tail":(0,0,.10)}),
                   (41,neutral),(61,{"fin.L":(0,-.16,0),"fin.R":(0,.16,0),"tail":(0,0,-.10)}),(81,neutral)]:
    g.key_pose(arm,frame,pose)
attack=bpy.data.actions.new("NeedleManta_Attack"); attack.use_fake_user=True; arm.animation_data.action=attack
for frame,pose in [(1,neutral),(10,{"fin.L":(0,.36,0),"fin.R":(0,-.36,0),"tail":(.24,0,0)}),
                   (18,{"fin.L":(0,-.42,0),"fin.R":(0,.42,0),"tail_tip":(-.3,0,0)}),(30,neutral)]:
    g.key_pose(arm,frame,pose)
arm.animation_data.action=idle
bpy.context.scene.frame_start=1; bpy.context.scene.frame_end=81; bpy.context.scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(source,"needle-manta-rigged-source-v01.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(models,"needle-manta-rigged-v01.fbx"),
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,
    use_armature_deform_only=True,bake_anim=True,bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False,bake_anim_force_startend_keying=True)
print("NEEDLE_MANTA_FBX_READY")
