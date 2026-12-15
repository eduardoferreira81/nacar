"""Generate an original, rigged 3D Nemi model and export a Unity FBX.

This character reuses the small mesh/rig utility library from the Eshira
pipeline, while all of Nemi's silhouette, costume, face, staff and materials
are authored separately from the original Nácar character references.
"""

import bpy
import importlib.util
import math
import os
import sys
from mathutils import Vector


ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RESOURCE_DIR = os.path.join(ROOT, "Assets", "Resources", "Characters", "Models")
SOURCE_DIR = os.path.join(ROOT, "Assets", "Art", "Characters", "Nemi")
PREVIEW_DIR = os.path.join(ROOT, "..", "..", "work", "ArtProof", "Characters")
os.makedirs(RESOURCE_DIR, exist_ok=True)
os.makedirs(SOURCE_DIR, exist_ok=True)
os.makedirs(PREVIEW_DIR, exist_ok=True)

spec = importlib.util.spec_from_file_location(
    "nacar_eshira_mesh_utilities", os.path.join(ROOT, "Tools", "GenerateEshiraRigged.py"))
meshlib = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = meshlib
spec.loader.exec_module(meshlib)

MATS = meshlib.MATS


def rotate_about(obj, pivot, axis, angle):
    """Rotate authored vertices around their attachment point."""
    from mathutils import Matrix
    p = Vector(pivot)
    transform = Matrix.Translation(p) @ Matrix.Rotation(angle, 4, axis) @ Matrix.Translation(-p)
    obj.data.transform(transform)


def tidecoat():
    # Folds open towards the hem and settle into the fitted waist.
    profile=[(.27,.36,.29),(.43,.40,.30),(.68,.36,.28),(.94,.31,.24),(1.12,.27,.20),(1.35,.25,.18)]
    verts=[]; faces=[]; sides=64
    for z,rx,ry in profile:
        amount=max(0, min(1, (1.25-z)/.98))
        for i in range(sides):
            a=math.tau*i/sides
            fold=1+amount*(.052*math.cos(9*a+.5)+.023*math.cos(15*a-.3))
            verts.append((rx*math.cos(a)*fold,ry*math.sin(a)*fold,z+.012*amount**3*math.cos(9*a)))
    for row in range(len(profile)-1):
        for i in range(sides):
            a=row*sides+i; b=row*sides+(i+1)%sides
            faces.append((a,b,b+sides,a+sides))
    faces.extend((tuple(reversed(range(sides))),tuple((len(profile)-1)*sides+i for i in range(sides))))
    return meshlib.mesh_object("Nemi | folded tidewoven longcoat",verts,faces,"teal","pelvis")


def add_costume_and_body():
    # The palette and broad layered silhouette follow Nemi's own cartographer
    # design: tide-blue mantle, pale shell scales, woven ivory coat and brass.
    MATS.update({
        "skin": meshlib.make_material("Nemi skin - warm umber", (.55, .31, .20), .0, .43),
        "hair": meshlib.make_material("Nemi hair - chestnut ink", (.105, .043, .032), .02, .32),
        "hair_light": meshlib.make_material("Nemi hair - copper threads", (.34, .13, .065), .10, .35),
        "hair_pearl": meshlib.make_material("Nemi hair - moonlit strands", (.67, .47, .31), .18, .34),
        "teal": meshlib.make_material("Nemi mantle - deep current", (.018, .17, .19), .12, .42),
        "teal_light": meshlib.make_material("Nemi mantle - sea-glass weave", (.06, .34, .34), .10, .38),
        "ivory": meshlib.make_material("Nemi coat - tide ivory", (.72, .67, .54), .08, .53),
        "ivory_light": meshlib.make_material("Nemi shell scales - pearl", (.87, .82, .70), .28, .24),
        "rose_shell": meshlib.make_material("Nemi shell scales - blush edge", (.71, .46, .36), .22, .30),
        "gold": meshlib.make_material("Nemi hardware - aged brass", (.48, .27, .12), .38, .34),
        "gold_light": meshlib.make_material("Nemi hardware - polished brass", (.85, .57, .25), .50, .26),
        "mint": meshlib.make_material("Nemi astrolabe - tidal pearl", (.12, .66, .62), .26, .18, (.08, .38, .35)),
        "leather": meshlib.make_material("Nemi satchel - weathered leather", (.20, .095, .055), .02, .60),
        "dark": meshlib.make_material("Nemi trousers - storm charcoal", (.085, .105, .11), .04, .72),
        "eye": meshlib.make_material("Nemi eyes - ivory", (.91, .79, .62), .0, .28),
        "iris": meshlib.make_material("Nemi eyes - deep jade", (.035, .16, .15), .08, .22),
        "rose": meshlib.make_material("Nemi face - warm rose", (.51, .20, .16), .0, .45),
    })
    p = []

    # Wide trousers, articulated boots and a split, ankle-length tidecoat.
    for side, suffix in ((-1, "L"), (1, "R")):
        trouser=meshlib.tapered_form("Nemi | gathered trouser " + suffix,
            [(.20,.12,.15,0),(.34,.15,.18,0),(.62,.17,.19,0),(.83,.15,.16,0)],
            "dark", "thigh." + suffix, 24, math.pi/10)
        # Each leg must sit under its own hip and follow its own thigh bone.
        from mathutils import Matrix
        trouser.data.transform(Matrix.Translation((side*.15,0,0)))
        meshlib.segment("Nemi | shin wrap " + suffix,
            (side*.15,0,.46),(side*.15,.01,.17),.078,"teal_light","shin."+suffix,.060,14)
        meshlib.sphere("Nemi | knee shell " + suffix,(side*.15,.03,.48),(.09,.10,.075),"gold","shin."+suffix,18,12)
        meshlib.segment("Nemi | field boot " + suffix,
            (side*.15,-.12,.13),(side*.15,.26,.10),.085,"leather","foot."+suffix,.052,16)
        meshlib.segment("Nemi | boot brass seam " + suffix,
            (side*.15,.185,.11),(side*.15,.15,.29),.075,"gold_light","shin."+suffix,.055,12)

    tidecoat()
    for side in (-1,1):
        meshlib.curved_tube("Nemi | coat rear piping " + str(side),
            [(side*.15,-.17,1.12),(side*.20,-.21,.94),(side*.25,-.24,.68),
             (side*.29,-.24,.43),(side*.26,-.23,.28)],.012,"gold_light","pelvis",[.4,.8,1,.9,.5])
    meshlib.tapered_form("Nemi | ivory center stole",
        [(.31,.12,.035,.285),(.48,.15,.04,.29),(.78,.14,.04,.25),
         (1.08,.12,.035,.205),(1.30,.10,.03,.18)],"ivory_light","pelvis",24)
    for side in (-1,1):
        meshlib.flowing_cloth_panel("Nemi | split coat panel "+str(side),
            [(side*.15,.16,1.31,.09),(side*.17,.19,1.08,.10),
             (side*.22,.22,.80,.12),(side*.27,.25,.49,.13),(side*.29,.24,.29,.11)],
            "ivory" if side<0 else "teal_light","pelvis",12)
        meshlib.curved_tube("Nemi | front hem embroidery "+str(side),
            [(side*.22,.18,1.23),(side*.26,.23,1.03),(side*.32,.26,.78),
             (side*.38,.28,.48),(side*.38,.26,.31)],.012,"gold_light","pelvis",[.25,.8,1,.9,.25])
        for j in range(4):
            z=.42+j*.14
            x=side*(.30-j*.025)
            meshlib.curved_tube("Nemi | woven wave motif %d %d"%(side,j),
                [(x-side*.055,.295,z-.025),(x,.304,z),(x+side*.045,.285,z+.035)],
                .007,"gold" if side<0 else "ivory_light","pelvis",[.15,1,.15])
    meshlib.sphere("Nemi | waist and belt core",(0,0,1.01),(.26,.18,.22),"teal","spine")
    meshlib.tapered_form("Nemi | fitted linen bodice",
        [(1.12,.22,.15,0),(1.28,.29,.18,0),(1.49,.32,.17,0),(1.61,.23,.14,0)],
        "ivory","chest",32)
    meshlib.tapered_form("Nemi | tailored mantle yoke",
        [(1.40,.33,.185,-.005),(1.49,.37,.20,-.005),(1.57,.33,.18,-.005),
         (1.64,.19,.135,0),(1.67,.12,.105,0)],"teal","chest",40)
    meshlib.torus("Nemi | raised collar piping",(0,0,1.66),.115,.014,"gold_light","chest","horizontal",32,8)
    for side in (-1,1):
        meshlib.curved_tube("Nemi | mantle front seam "+str(side),
            [(side*.10,.11,1.64),(side*.17,.17,1.56),(side*.25,.15,1.49),(side*.32,.10,1.43)],
            .012,"gold_light","chest",[.4,1,.8,.2])
        meshlib.curved_tube("Nemi | bodice seam "+str(side),
            [(side*.22,.12,1.42),(side*.19,.15,1.32),(side*.14,.15,1.19),(side*.12,.15,1.10)],
            .008,"teal_light","chest",[.3,.8,1,.2])
    meshlib.torus("Nemi | brass tide belt",(0,.0,1.075),.27,.028,"gold","pelvis","horizontal",40,8)
    meshlib.sphere("Nemi | compass clasp",(0,.205,1.08),(.075,.032,.095),"gold_light","pelvis",20,12)
    meshlib.sphere("Nemi | moonstone clasp center",(0,.234,1.09),(.033,.013,.042),"mint","pelvis",16,10)

    # Embroidered asymmetric mantle and wave-shaped hems.
    meshlib.flowing_cloth_panel("Nemi | long back mantle",
        [(0,-.17,1.65,.31),(0,-.22,1.42,.43),(.015,-.28,1.12,.49),
         (.035,-.33,.80,.52),(.02,-.35,.54,.58)],"teal","chest",14)
    for side in (-1,1):
        meshlib.curved_tube("Nemi | mantle gold piping " + str(side),
            [(side*.18,-.20,1.58),(side*.31,-.245,1.32),(side*.38,-.30,1.02),
             (side*.48,-.34,.75),(side*.53,-.35,.57)],.014,"gold_light","chest",
            [.5,.9,1,.8,.2])
        meshlib.curved_tube("Nemi | mantle tide stitch " + str(side),
            [(side*.10,-.24,1.49),(side*.19,-.28,1.20),(side*.21,-.33,.91),
             (side*.12,-.37,.68)],.007,"mint","chest",[.2,.8,.7,.1])
    for side in (-1,1):
        for row in range(3):
            for col in range(3):
                x=side*(.27+row*.025)
                y=(col-1)*.061
                z=1.64-row*.052-abs(col-1)*.018
                scale=meshlib.sphere("Nemi | layered shoulder shell %d-%d-%d"%(side,row,col),
                    (x,y,z),(.075,.056,.044),"ivory_light" if (row+col)%2==0 else "rose_shell","chest",20,12)
                rotate_about(scale,(x,y,z),"Y",side*(.18+row*.08))
                meshlib.segment("Nemi | shell gold edge %d-%d-%d"%(side,row,col),
                    (x-side*.046,y+.038,z-.020),(x+side*.048,y+.038,z+.005),.006,"gold_light","chest",.004,8)

    # Small leather chart satchel and tools make Nemi read as a cartographer.
    meshlib.sphere("Nemi | right hip satchel",(.355,.0,.91),(.16,.13,.21),"leather","pelvis",22,16)
    meshlib.segment("Nemi | satchel strap",(.25,.13,1.37),(.36,.14,.83),.027,"gold","chest",.023,10)
    for z in (.84,.94,1.04):
        meshlib.torus("Nemi | satchel brass clasp",(.355,.12,z),.10,.012,"gold_light","pelvis","front",20,7)
    meshlib.sphere("Nemi | map cylinder",(.47,-.03,.95),(.07,.18,.09),"ivory","pelvis",16,10)

    # Face and sculpted hair are separate material forms within one skinned mesh.
    meshlib.segment("Nemi | neck",(0,0,1.58),(0,.008,1.79),.092,"skin","neck",.086,16)
    meshlib.sculpted_head("Nemi | face",(0,.022,1.97),"skin","head")
    meshlib.sphere("Nemi | wavy hair cap",(0,-.035,2.075),(.18,.145,.15),"hair","head",28,18)
    for side in (-1,1):
        eye_bone="eye."+("L" if side<0 else "R")
        meshlib.sphere("Nemi | ear",(side*.16,.008,1.96),(.042,.035,.073),"skin","head",14,9)
        meshlib.sphere("Nemi | eye white",(side*.061,.158,1.997),(.028,.014,.017),"eye",eye_bone,16,10)
        meshlib.sphere("Nemi | jade iris",(side*.061,.171,1.997),(.013,.008,.014),"iris",eye_bone,14,9)
        meshlib.sphere("Nemi | eye glint",(side*.057,.179,2.003),(.004,.003,.005),"ivory_light",eye_bone,10,7)
        meshlib.segment("Nemi | brow",(side*.09,.148,2.037),(side*.035,.16,2.04),.008,"hair_light","head",.006,8)
        meshlib.curved_tube("Nemi | upper eyelid " + str(side),
            [(side*.034,.164,1.998),(side*.052,.172,2.014),
             (side*.073,.168,2.012),(side*.090,.155,1.999)],
            .005,"hair_light",eye_bone,[.25,.85,.8,.15])
        meshlib.curved_tube("Nemi | lower eyelid " + str(side),
            [(side*.035,.164,1.991),(side*.060,.171,1.981),(side*.087,.155,1.991)],
            .004,"rose",eye_bone,[.15,.8,.15])
        meshlib.sphere("Nemi | cheek color",(side*.09,.134,1.95),(.025,.01,.016),"rose","head",12,8)
        meshlib.sphere("Nemi | shell earring",(side*.17,.01,1.88),(.03,.036,.05),"gold_light","head",14,9)
        meshlib.sphere("Nemi | pearl earring",(side*.175,.045,1.82),(.023,.023,.03),"mint","head",12,8)
        meshlib.curved_tube("Nemi | long wave lock " + str(side),
            [(side*.10,-.11,2.06),(side*.20,-.14,1.88),(side*.22,-.12,1.64),
             (side*.31,-.10,1.42),(side*.27,-.08,1.18)],.048,"hair","head",[1,.9,.72,.46,.12])
        meshlib.curved_tube("Nemi | copper curl " + str(side),
            [(side*.13,-.12,2.13),(side*.25,-.14,1.98),(side*.29,-.13,1.77),
             (side*.24,-.12,1.57)],.018,"hair_light","head",[.25,.7,.6,.05])
        meshlib.curved_tube("Nemi | temple curl " + str(side),
            [(side*.12,.065,2.11),(side*.16,.12,2.055),(side*.12,.145,1.99)],.028,"hair","head",[.4,1,.05])
    meshlib.sphere("Nemi | nose bridge",(0,.163,1.991),(.012,.016,.039),"skin","head",18,12)
    meshlib.sphere("Nemi | nose tip",(0,.179,1.968),(.018,.019,.017),"skin","head",18,12)
    for side in (-1,1):
        meshlib.sphere("Nemi | nose wing",(side*.016,.166,1.963),(.012,.012,.010),"skin","head",12,8)
        # Fine strands follow the cap and frame the face.
        for j in range(4):
            x=side*(.065+j*.028)
            meshlib.curved_tube("Nemi | swept hair strand %d %d"%(side,j),
                [(x*.30,.01,2.215),(x*.75,.105,2.16),(x,.126,2.105),
                 (x*1.35,.10,2.035),(x*1.40,.04,1.94)],
                .010 if j%2 else .015,"hair_light" if j==2 else "hair","head",[.15,.9,1,.8,.08])
        # Soft lower cheek contour, in the same skin material.
        meshlib.sphere("Nemi | cheekbone",(side*.088,.115,1.966),(.041,.023,.030),"skin","head",20,12)
    meshlib.curved_tube("Nemi | upper lip",[(-.026,.147,1.926),(-.010,.155,1.932),
        (0,.158,1.928),(.010,.155,1.932),(.026,.147,1.926)],.005,"rose","head",[.1,.8,.7,.8,.1])
    meshlib.curved_tube("Nemi | lower lip",[(-.023,.148,1.923),(0,.157,1.919),(.023,.148,1.923)],
        .005,"rose","head",[.1,1,.1])
    # Sculpted locks fan down the back, with a few copper-highlight strands.
    for i in range(7):
        x=(i-3)*.047
        length=.67+(.14 if i%2 else 0)
        meshlib.curved_tube("Nemi | back wave %02d"%i,
            [(x,-.12,2.08),(x*1.15,-.19,1.92),(x*1.35,-.23,1.72),
             (x*1.55,-.18,1.53),(x*1.7,-.12,2.08-length)],
            .035 if i%2 else .044,"hair_light" if i in (1,5) else "hair","head",
            [.2,.75,1,.7,.05])
    meshlib.torus("Nemi | braided hair tie",(0,-.15,1.72),.075,.017,"gold_light","head","front",24,8)
    meshlib.sphere("Nemi | hair-tie pearl",(0,-.23,1.72),(.035,.025,.035),"mint","head",14,9)

    # Arms in a relaxed A-pose, with woven sleeves and shell cuffs.
    for side, suffix in ((-1,"L"),(1,"R")):
        shoulder=(side*.27,0,1.57)
        elbow=(side*.43,.01,1.34)
        wrist=(side*.53,.065,1.12)
        hand=(side*.59,.12,1.05)
        meshlib.sphere("Nemi | shoulder joint "+suffix,shoulder,(.085,.105,.105),"teal","chest",18,12)
        meshlib.segment("Nemi | linen sleeve "+suffix,shoulder,elbow,.10,"ivory","upper_arm."+suffix,.082,16)
        meshlib.sphere("Nemi | elbow "+suffix,elbow,(.067,.068,.067),"skin","forearm."+suffix,14,9)
        meshlib.segment("Nemi | bracer "+suffix,elbow,wrist,.067,"teal","forearm."+suffix,.052,14)
        meshlib.torus("Nemi | shell cuff "+suffix,wrist,.071,.014,"gold_light","forearm."+suffix,"side",20,7)
        meshlib.segment("Nemi | palm "+suffix,wrist,hand,.055,"skin","hand."+suffix,.065,12)
        for finger in range(4):
            offset=(finger-1.5)*.024
            meshlib.segment("Nemi | finger %d %s"%(finger,suffix),
                (side*.59+offset,.125,1.055),(side*.605+offset,.16,.995),.012,
                "skin","hand."+suffix,.007,7)

    # Nemi's original tide-cartographer astrolabe, held in her left hand.
    staff_bone="hand.L"
    meshlib.segment("Nemi | astrolabe brass haft",(-.61,.115,.12),(-.72,.12,1.96),.031,"gold",staff_bone,.026,12)
    for z in (.32,.42,1.48,1.57):
        meshlib.torus("Nemi | staff collar",(-.61-(z-.12)*.06,.115,z),.05,.012,"gold_light",staff_bone,"horizontal",20,8)
    center=(-.72,.12,2.02)
    meshlib.sphere("Nemi | astrolabe tidal lens",center,(.105,.075,.11),"mint",staff_bone,24,16)
    meshlib.torus("Nemi | astrolabe meridian ring",center,.235,.023,"gold_light",staff_bone,"front",48,8)
    ring=meshlib.torus("Nemi | astrolabe cross-ring",center,.17,.017,"ivory_light",staff_bone,"side",40,8)
    rotate_about(ring,center,"Y",math.radians(22))
    for i in range(6):
        a=math.tau*i/6
        meshlib.sphere("Nemi | astrolabe pearl %d"%i,
            (center[0]+math.cos(a)*.245,center[1],center[2]+math.sin(a)*.245),
            (.027,.027,.027),"gold_light" if i%2 else "mint",staff_bone,12,8)


def setup_preview():
    scene=bpy.context.scene
    scene.render.engine="CYCLES"
    scene.cycles.samples=32
    scene.render.resolution_x=1000
    scene.render.resolution_y=1300
    scene.render.resolution_percentage=100
    scene.render.image_settings.file_format="PNG"
    scene.render.film_transparent=True
    camera_data=bpy.data.cameras.new("Nemi portrait camera")
    camera=bpy.data.objects.new("Nemi portrait camera",camera_data)
    bpy.context.collection.objects.link(camera)
    camera.location=(3.0,7.2,2.92)
    direction=Vector((0,0,1.2))-camera.location
    camera.rotation_euler=direction.to_track_quat("-Z","Y").to_euler()
    camera.data.type="ORTHO"
    camera.data.ortho_scale=2.78
    scene.camera=camera
    for name,location,power,size,color in (
        ("Nemi key - warm pearl",(3,4,5),700,4.2,(1.0,.78,.53)),
        ("Nemi fill - sea glass",(-4,2,2.8),460,4.0,(.30,.78,.78)),
        ("Nemi rim - sunrise",(0,-3,4.5),900,3.0,(1.0,.57,.28)),
    ):
        data=bpy.data.lights.new(name,"AREA")
        obj=bpy.data.objects.new(name,data)
        bpy.context.collection.objects.link(obj)
        data.energy=power
        data.shape="DISK"
        data.size=size
        data.color=color
        obj.location=location
        obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat("-Z","Y").to_euler()
    scene.world.color=(.035,.065,.08)
    scene.view_settings.view_transform="AgX"
    scene.render.filepath=os.path.join(PREVIEW_DIR,"nemi-rigged-model-v01.png")
    scene.frame_set(1)


def main():
    meshlib.reset_scene()
    bpy.context.preferences.filepaths.save_version=0
    MATS.clear()
    add_costume_and_body()
    arm=meshlib.build_armature()
    arm.name="Nemi_Rig"
    arm.data.name="Nemi Cartographer Rig"
    arm["rig_notes"]="18-bone original cartographer rig; rigid costume weights share the Eshira prototype archetype."
    mesh_parts=[obj for obj in bpy.context.scene.objects if obj.type=="MESH"]
    meshlib.attach_rig(arm,mesh_parts)
    joined=meshlib.join_skin_meshes(mesh_parts)
    joined.name="Nemi_SkinnedMesh"
    meshlib.make_animations(arm)
    bpy.data.actions.get("Eshira_Idle").name="Nemi_Idle"
    bpy.data.actions.get("Eshira_Cast").name="Nemi_Cast"
    setup_preview()
    blend_path=os.path.join(SOURCE_DIR,"nemi-rigged-source-v01.blend")
    fbx_path=os.path.join(RESOURCE_DIR,"nemi-rigged-v01.fbx")
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    bpy.ops.export_scene.fbx(filepath=fbx_path,use_selection=False,
        object_types={"ARMATURE","MESH"},apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",axis_up="Y",add_leaf_bones=False,use_armature_deform_only=True,
        bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
        bake_anim_force_startend_keying=True,bake_anim_step=1.0,
        bake_anim_simplify_factor=1.0,path_mode="AUTO",embed_textures=False)
    if os.environ.get("NACAR_SKIP_PORTRAIT") != "1":
        bpy.ops.render.render(write_still=True)
    print("NEMI_ASSET",blend_path,fbx_path,
          {"bones":len(arm.data.bones),"skinned_meshes":sum(1 for o in bpy.context.scene.objects if o.type=="MESH"),
           "actions":[action.name for action in bpy.data.actions]})


if __name__=="__main__":
    main()
