"""Build the original 3D Guardião de Sal and export a skinned Unity FBX."""

import bpy
import importlib.util
import math
import os
import sys
from mathutils import Vector

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MODEL_DIR = os.path.join(ROOT, "Assets", "Resources", "Characters", "Models")
SOURCE_DIR = os.path.join(ROOT, "Assets", "Art", "Enemies", "SalineGuardian")
PREVIEW_DIR = os.path.join(ROOT, "..", "..", "work", "ArtProof", "Enemies")
os.makedirs(MODEL_DIR, exist_ok=True)
os.makedirs(SOURCE_DIR, exist_ok=True)
os.makedirs(PREVIEW_DIR, exist_ok=True)

spec = importlib.util.spec_from_file_location(
    "nacar_mesh_utilities", os.path.join(ROOT, "Tools", "GenerateEshiraRigged.py"))
meshlib = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = meshlib
spec.loader.exec_module(meshlib)
MATS = meshlib.MATS


def build_guardian():
    MATS.clear()
    MATS.update({
        "basalt": meshlib.make_material("Guardian | tide basalt", (.105, .17, .19), .18, .38),
        "deep": meshlib.make_material("Guardian | abyss iron", (.035, .065, .075), .48, .28),
        "shell": meshlib.make_material("Guardian | salt shell", (.58, .64, .59), .24, .3),
        "shell_light": meshlib.make_material("Guardian | broken nacre", (.83, .78, .62), .32, .22),
        "copper": meshlib.make_material("Guardian | drowned copper", (.43, .22, .11), .66, .3),
        "copper_light": meshlib.make_material("Guardian | worn copper edge", (.76, .43, .19), .56, .24),
        "glow": meshlib.make_material("Guardian | ember in salt", (.94, .28, .055), .12, .18, (.95, .19, .025)),
        "cloth": meshlib.make_material("Guardian | kelp-dark bindings", (.085, .12, .11), .02, .72),
    })
    parts = []

    # Weighted greaves and a broad, layered torso establish a heavy sentinel silhouette.
    for side, suffix in ((-1, "L"), (1, "R")):
        thigh=meshlib.tapered_form("Sal guardian | wrapped thigh " + suffix,
            [(.22,.14,.15,0),(.36,.17,.17,0),(.62,.19,.18,0),(.83,.16,.15,0)],
            "cloth", "thigh." + suffix, 20, math.pi / 8)
        from mathutils import Matrix
        thigh.data.transform(Matrix.Translation((side*.16,0,0)))
        meshlib.sphere("Sal guardian | knee joint " + suffix,(side*.16,.035,.48),
            (.115,.12,.105),"basalt","shin."+suffix,20,12)
        meshlib.torus("Sal guardian | knee binding " + suffix,(side*.16,.035,.49),
            .103,.015,"copper_light","shin."+suffix,"horizontal",24,8)
        meshlib.segment("Sal guardian | basalt greave " + suffix,
            (side*.16,0,.48),(side*.16,.01,.16),.105,"basalt","shin."+suffix,.082,16)
        meshlib.segment("Sal guardian | copper greave ridge " + suffix,
            (side*.16,.093,.45),(side*.16,.092,.18),.018,"copper_light","shin."+suffix,.012,8)
        meshlib.sphere("Sal guardian | iron boot " + suffix,
            (side*.16,.075,.105),(.15,.22,.115),"deep","foot."+suffix,20,12)

    meshlib.tapered_form("Sal guardian | shell-plated cuirass",
        [(.79,.34,.25,0),(.96,.50,.33,0),(1.22,.54,.35,0),
         (1.47,.47,.32,0),(1.68,.35,.27,0),(1.79,.29,.24,0)],
        "basalt","spine",36,math.pi/10)
    meshlib.tapered_form("Sal guardian | lower shell apron",
        [(.61,.29,.20,0),(.69,.38,.24,0),(.84,.37,.24,0),(.99,.33,.23,0)],
        "deep","pelvis",32,math.pi/8)
    meshlib.tapered_form("Sal guardian | split salt tabard",
        [(.51,.16,.05,.22),(.64,.19,.06,.23),(.78,.16,.05,.20),(.91,.11,.04,.18)],
        "shell","pelvis",22)
    meshlib.tapered_form("Sal guardian | layered sternum plate",
        [(1.10,.26,.045,.275),(1.22,.34,.06,.285),(1.43,.31,.06,.275),(1.58,.21,.045,.23)],
        "shell","chest",24,math.pi/10)
    meshlib.sphere("Sal guardian | chest seal",(0,.345,1.40),(.15,.035,.14),"copper","chest",24,14)
    meshlib.sphere("Sal guardian | seal ember",(0,.377,1.40),(.045,.015,.055),"glow","chest",18,12)
    for row in range(3):
        z=1.12+row*.13
        for side in (-1,1):
            scale=meshlib.sphere("Sal guardian | overlapping chest scale %d %d"%(row,side),
                (side*(.22-row*.025),.245,z),(.13,.035,.085),"shell_light" if (row+side)%2==0 else "shell","chest",18,10)
            scale.rotation_euler[1]=side*.10

    # Overlapping shell pauldrons and a faceted mask distinguish the unit at battle scale.
    for side in (-1,1):
        shoulder=(side*.46,.015,1.66)
        meshlib.sphere("Sal guardian | shoulder shell "+str(side),shoulder,(.27,.20,.20),"shell","chest",24,14)
        meshlib.sphere("Sal guardian | shoulder cap "+str(side),(side*.46,.17,1.70),(.19,.07,.13),"shell_light","chest",20,12)
        meshlib.segment("Sal guardian | shoulder copper rim "+str(side),
            (side*.25,.205,1.73),(side*.66,.18,1.68),.025,"copper_light","chest",.014,10)
        meshlib.segment("Sal guardian | horn "+str(side),
            (side*.50,.01,1.77),(side*.67,.015,2.12),.082,"shell_light","chest",.006,14)
        # Three overlapping reef scales break the smooth pauldron into armor.
        for row in range(3):
            x=side*(.30+row*.11)
            z=1.785-row*.045
            scale=meshlib.sphere("Sal guardian | pauldron reef scale %d %d"%(side,row),
                (x,.126,z),(.082,.085,.052),"shell_light" if row!=1 else "shell","chest",18,10)
            scale.rotation_euler[1]=side*.18
            meshlib.curved_tube("Sal guardian | pauldron copper grain %d %d"%(side,row),
                [(x-side*.045,.196,z+.015),(x,.211,z+.030),(x+side*.040,.194,z+.008)],
                .008,"copper_light","chest",[.12,1,.12])
        meshlib.sphere("Sal guardian | eye socket "+str(side),(side*.092,.203,2.02),(.046,.018,.025),"deep","head",16,10)
        meshlib.sphere("Sal guardian | amber eye "+str(side),(side*.092,.219,2.02),(.019,.009,.012),"glow","head",14,9)

    meshlib.segment("Sal guardian | neck",(0,0,1.66),(0,0,1.86),.16,"deep","neck",.14,16)
    meshlib.sphere("Sal guardian | mask helm",(0,-.015,2.06),(.205,.18,.19),"basalt","head",28,18)
    meshlib.tapered_form("Sal guardian | face guard",
        [(1.80,.12,.07,.19),(1.92,.16,.065,.19),(2.06,.15,.055,.18),(2.16,.10,.04,.17)],
        "deep","head",20,math.pi/10)
    meshlib.segment("Sal guardian | brow plate",(-.17,.21,2.10),(.17,.21,2.10),.026,"copper_light","head",.018,10)
    meshlib.segment("Sal guardian | mask seam",(0,.246,1.86),(0,.246,2.09),.009,"glow","head",.006,8)
    for side in (-1,1):
        meshlib.tapered_form("Sal guardian | cheek guard "+str(side),
            [(1.83,.055,.035,side*.17),(1.90,.085,.045,side*.17),(1.98,.075,.04,side*.16)],
            "copper","head",12,math.pi/10)

    # Jointed arms with shell guards; both weapons are rigid-weighted to the hands.
    for side, suffix in ((-1,"L"),(1,"R")):
        shoulder=(side*.39,0,1.58)
        elbow=(side*.52,.01,1.28)
        wrist=(side*.60,.08,1.02)
        hand=(side*.63,.13,.91)
        meshlib.sphere("Sal guardian | shoulder joint "+suffix,shoulder,(.13,.14,.15),"basalt","chest",18,12)
        meshlib.segment("Sal guardian | upper arm "+suffix,shoulder,elbow,.13,"basalt","upper_arm."+suffix,.105,16)
        meshlib.sphere("Sal guardian | elbow "+suffix,elbow,(.10,.11,.10),"copper","forearm."+suffix,16,10)
        meshlib.segment("Sal guardian | salt bracer "+suffix,elbow,wrist,.105,"shell","forearm."+suffix,.082,16)
        meshlib.torus("Sal guardian | copper wrist ring "+suffix,wrist,.095,.018,"copper_light","forearm."+suffix,"side",20,7)
        meshlib.segment("Sal guardian | gauntlet "+suffix,wrist,hand,.075,"deep","hand."+suffix,.09,12)

    # Original six-sided coral shield, held on the left arm.
    shield_center=(-.83,.20,1.22)
    boundary=[(-.22,.32),(-.39,.14),(-.34,-.28),(0,-.47),(.34,-.28),(.39,.14),(.22,.32)]
    verts=[]
    for y in (.105,-.105):
        verts.extend((shield_center[0]+x,shield_center[1]+y,shield_center[2]+z) for x,z in boundary)
    faces=[tuple(range(7)),tuple(range(13,6,-1))]
    for i in range(7):
        n=(i+1)%7
        faces.append((i,n,7+n,7+i))
    meshlib.mesh_object("Sal guardian | broken reef shield",verts,faces,"shell_light","hand.L",False)
    meshlib.torus("Sal guardian | shield copper rim",shield_center,.30,.027,"copper_light","hand.L","front",40,8)
    meshlib.sphere("Sal guardian | shield seal",(-.83,.315,1.22),(.060,.024,.072),"glow","hand.L",18,12)
    # A raised tide compass gives the broad shield a readable, original crest.
    crest=(-.83,.322,1.22)
    meshlib.torus("Sal guardian | shield tide compass",crest,.175,.012,"copper_light","hand.L","front",36,7)
    meshlib.curved_tube("Sal guardian | shield meridian",
        [(-.83,.324,.81),(-.83,.326,1.04),(-.83,.328,1.22),(-.83,.326,1.40),(-.83,.324,1.55)],
        .012,"copper","hand.L",[.1,.7,1,.7,.1])
    meshlib.curved_tube("Sal guardian | shield current left",
        [(-1.09,.325,1.37),(-.99,.328,1.31),(-.91,.329,1.24),(-.83,.329,1.22)],
        .011,"copper_light","hand.L",[.1,.7,1,.2])
    meshlib.curved_tube("Sal guardian | shield current right",
        [(-.83,.329,1.22),(-.75,.329,1.24),(-.67,.328,1.31),(-.57,.325,1.37)],
        .011,"copper_light","hand.L",[.2,1,.7,.1])
    for side in (-1,1):
        meshlib.sphere("Sal guardian | shield salt pearl "+str(side),
            (-.83+side*.23,.319,1.22),(.038,.024,.038),"shell","hand.L",14,9)

    # Tall saltglass cleaver with a hooked, faceted blade.
    meshlib.segment("Sal guardian | cleaver haft",(.64,.13,.91),(.74,.13,1.91),.045,"copper","hand.R",.035,12)
    meshlib.torus("Sal guardian | cleaver guard",(.72,.13,1.05),.12,.024,"copper_light","hand.R","front",24,8)
    blade_front=[(.70,.16,1.58),(.83,.16,1.83),(1.10,.16,2.03),(1.06,.16,1.78),
                 (.95,.16,1.55),(.86,.16,1.37),(.81,.16,1.59)]
    blade_back=[(x,y-.09,z) for x,y,z in blade_front]
    blade_verts=blade_front+blade_back
    blade_faces=[tuple(range(7)),tuple(range(13,6,-1))]
    for i in range(7):
        n=(i+1)%7
        blade_faces.append((i,n,7+n,7+i))
    meshlib.mesh_object("Sal guardian | tideglass hook blade",blade_verts,blade_faces,"shell","hand.R",False)
    meshlib.segment("Sal guardian | blade ember channel",(.79,.215,1.53),(.98,.215,1.84),.018,"glow","hand.R",.009,8)
    meshlib.curved_tube("Sal guardian | blade salt edge",
        [(.83,.171,1.83),(.99,.171,1.97),(1.095,.171,2.02)],
        .018,"shell_light","hand.R",[.18,1,.08])
    meshlib.sphere("Sal guardian | blade crown pearl",(1.095,.17,2.02),(.035,.025,.04),"copper_light","hand.R",14,9)

    arm=meshlib.build_armature()
    arm.name="SalineGuardian_Rig"
    arm.data.name="Guardião de Sal Rig"
    arm["rig_notes"]="18-bone reusable humanoid combat rig; all enemy costume and weapon pieces are rigid weighted."
    parts=[obj for obj in bpy.context.scene.objects if obj.type=="MESH"]
    meshlib.attach_rig(arm,parts)
    skin=meshlib.join_skin_meshes(parts)
    skin.name="SalineGuardian_SkinnedMesh"

    scene=bpy.context.scene
    idle=bpy.data.actions.new("SalineGuardian_Idle")
    arm.animation_data_create()
    arm.animation_data.action=idle
    neutral={name:(0,0,0) for name in ("chest","head","upper_arm.R","forearm.R","upper_arm.L","forearm.L")}
    meshlib.key_pose(arm,1,neutral)
    meshlib.key_pose(arm,21,{"chest":(.012,0,0),"head":(0,0,-.016),"upper_arm.L":(.015,0,.018)})
    meshlib.key_pose(arm,41,{"chest":(0,0,0),"head":(0,0,0),"upper_arm.L":(0,0,0)})
    meshlib.key_pose(arm,61,{"chest":(-.012,0,0),"head":(0,0,.016),"upper_arm.L":(-.015,0,-.018)})
    meshlib.key_pose(arm,81,neutral)
    attack=bpy.data.actions.new("SalineGuardian_Attack")
    arm.animation_data.action=attack
    meshlib.key_pose(arm,1,neutral)
    meshlib.key_pose(arm,8,{"upper_arm.R":(0,-.32,-.24),"forearm.R":(0,-.42,.10),"chest":(.035,0,-.05)})
    meshlib.key_pose(arm,15,{"upper_arm.R":(0,-.88,-.30),"forearm.R":(0,-.70,.18),"chest":(.10,0,-.12),"upper_arm.L":(0,.14,.08)})
    meshlib.key_pose(arm,23,{"upper_arm.R":(0,-.36,.12),"forearm.R":(0,-.26,.08),"chest":(.035,0,.04)})
    meshlib.key_pose(arm,34,neutral)
    arm.animation_data.action=idle
    scene.frame_start,scene.frame_end=1,81
    idle.use_fake_user=True
    attack.use_fake_user=True
    return arm


def setup_preview():
    scene=bpy.context.scene
    scene.render.engine="CYCLES"
    scene.cycles.samples=32
    scene.render.resolution_x=1000
    scene.render.resolution_y=1300
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format="PNG"
    scene.render.film_transparent=True
    camera_data=bpy.data.cameras.new("Sal guardian portrait camera")
    camera=bpy.data.objects.new("Sal guardian portrait camera",camera_data)
    bpy.context.collection.objects.link(camera)
    camera.location=(3.0,7.2,3.05)
    camera.rotation_euler=(Vector((0,0,1.23))-camera.location).to_track_quat("-Z","Y").to_euler()
    camera.data.type="ORTHO"
    camera.data.ortho_scale=3.05
    scene.camera=camera
    for name,location,power,size,color in (
        ("Guardian key - salt dawn",(3,4,5),720,4.1,(1.0,.77,.53)),
        ("Guardian fill - tideglass",(-4,2,2.8),500,4.0,(.34,.78,.79)),
        ("Guardian rim - ember",(0,-3,4.5),950,3.0,(1.0,.43,.18)),
    ):
        data=bpy.data.lights.new(name,"AREA")
        obj=bpy.data.objects.new(name,data)
        bpy.context.collection.objects.link(obj)
        data.energy=power; data.shape="DISK"; data.size=size; data.color=color
        obj.location=location
        obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat("-Z","Y").to_euler()
    scene.world.color=(.035,.065,.08)
    scene.view_settings.view_transform="AgX"
    scene.render.filepath=os.path.join(PREVIEW_DIR,"saline-guardian-rigged-v01.png")


def main():
    meshlib.reset_scene()
    bpy.context.preferences.filepaths.save_version=0
    arm=build_guardian()
    setup_preview()
    source_path=os.path.join(SOURCE_DIR,"saline-guardian-rigged-source-v01.blend")
    fbx_path=os.path.join(MODEL_DIR,"saline-guardian-rigged-v01.fbx")
    bpy.ops.wm.save_as_mainfile(filepath=source_path)
    bpy.ops.export_scene.fbx(filepath=fbx_path,use_selection=False,
        object_types={"ARMATURE","MESH"},apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",axis_up="Y",add_leaf_bones=False,use_armature_deform_only=True,
        bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True,bake_anim_step=1.0,
        bake_anim_simplify_factor=1.0,path_mode="AUTO",embed_textures=False)
    if os.environ.get("NACAR_SKIP_PORTRAIT") != "1":
        bpy.ops.render.render(write_still=True)
    print("SALINE_GUARDIAN_ASSET",source_path,fbx_path,
          {"bones":len(arm.data.bones),"skinned_meshes":sum(1 for obj in bpy.context.scene.objects if obj.type=="MESH"),
           "actions":[action.name for action in bpy.data.actions]})


if __name__=="__main__":
    main()
