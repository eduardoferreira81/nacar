import bpy
from mathutils import Vector
import os

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
output=os.path.abspath(os.path.join(root,"..","..","work","ArtProof","Characters"))
os.makedirs(output,exist_ok=True)
bpy.ops.wm.open_mainfile(filepath=os.path.join(root,"Assets","Art","Characters","Brann","brann-rigged-source-v01.blend"))
scene=bpy.context.scene
scene.render.engine="CYCLES"
scene.cycles.samples=24
scene.render.resolution_x=720
scene.render.resolution_y=900
scene.render.resolution_percentage=100
scene.render.film_transparent=False
scene.world.color=(.09,.09,.14)
camera_data=bpy.data.cameras.new("Preview camera")
camera=bpy.data.objects.new("Preview camera",camera_data)
bpy.context.collection.objects.link(camera)
camera.location=(3.1,7.0,3.0)
camera.rotation_euler=(Vector((.12,0,1.13))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type='ORTHO'; camera.data.ortho_scale=2.85
scene.camera=camera
for name,loc,power,color in [("Key",(3,4,5),750,(1,.75,.48)),("Fill",(-4,2,3),500,(.48,.40,1)),("Rim",(0,-3,4),850,(.65,.32,1))]:
    data=bpy.data.lights.new(name,'AREA'); obj=bpy.data.objects.new(name,data)
    bpy.context.collection.objects.link(obj); obj.location=loc; data.energy=power; data.size=4; data.color=color
    obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat('-Z','Y').to_euler()
for frame,label in [(1,"idle"),(16,"attack")]:
    arm=next(obj for obj in scene.objects if obj.type=='ARMATURE')
    arm.animation_data.action=bpy.data.actions['Brann_Attack' if label=='attack' else 'Brann_Idle']
    scene.frame_set(frame)
    scene.render.filepath=os.path.join(output,"brann-"+label+"-v01.png")
    bpy.ops.render.render(write_still=True)
