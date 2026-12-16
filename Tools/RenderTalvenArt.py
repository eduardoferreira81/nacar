"""Render the original Talven portrait and collection illustration from her rig."""
import os
import bpy
from mathutils import Vector

root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
bpy.ops.wm.open_mainfile(filepath=os.path.join(root,'Assets','Art','Characters','Talven','talven-rigged-source-v01.blend'))
scene=bpy.context.scene
scene.render.engine='CYCLES'; scene.cycles.samples=32
scene.render.resolution_percentage=100
scene.render.film_transparent=True
scene.render.image_settings.file_format='PNG'; scene.render.image_settings.color_mode='RGBA'
camera=bpy.data.objects.new('Art camera',bpy.data.cameras.new('Art camera'))
bpy.context.collection.objects.link(camera); scene.camera=camera
camera.data.type='ORTHO'
for name,loc,power,color in [('Key',(3,4,5),850,(1,.78,.56)),('Fill',(-4,2,3),550,(.50,.74,1)),('Rim',(0,-3,4),1000,(1,.42,.29))]:
    data=bpy.data.lights.new(name,'AREA'); obj=bpy.data.objects.new(name,data)
    bpy.context.collection.objects.link(obj); obj.location=loc; data.energy=power; data.size=4; data.color=color
    obj.rotation_euler=(Vector((0,0,1.1))-obj.location).to_track_quat('-Z','Y').to_euler()
for width,height,scale,focus,folder,filename in [
    (768,1024,2.9,(-.12,0,1.16),'Characters/Battle','talven-fullbody-v01.png'),
    (512,512,1.13,(-.02,0,1.76),'Portraits','talven-forge-warden-v01.png')]:
    scene.render.resolution_x=width; scene.render.resolution_y=height
    camera.location=(2.5,7,2.8)
    camera.rotation_euler=(Vector(focus)-camera.location).to_track_quat('-Z','Y').to_euler()
    camera.data.ortho_scale=scale
    scene.render.filepath=os.path.join(root,'Assets','Resources',folder,filename)
    bpy.ops.render.render(write_still=True)
print('TALVEN_ART_READY')
