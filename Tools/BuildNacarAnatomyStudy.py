"""Create an editable, weighted anatomy study from the CC0 MakeHuman body.
Run in Blender background. This is not a finished game character.
"""
import bpy
import bmesh
import math
import sys
from pathlib import Path
from mathutils import Vector, Matrix

root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Tools'))
import GenerateEshiraRigged as rig

source=root/'Assets/Art/Studies/MakeHumanBase/body.obj'
output=root/'Assets/Art/Studies/MakeHumanBase'
rig.reset_scene()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.obj_import(filepath=str(source),forward_axis='NEGATIVE_Z',up_axis='Y')
body=bpy.context.selected_objects[0]
body.name='Nacar anatomy study'
bpy.context.view_layer.objects.active=body
body.data.transform(body.matrix_world)
body.matrix_world=Matrix.Identity(4)
# The filtered OBJ retains the original vertex indices, including unused
# helper vertices. Remove loose geometry before measuring or weighting.
bm=bmesh.new()
bm.from_mesh(body.data)
bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
bm.to_mesh(body.data)
bm.free()
# Bake orientation and normalize to the shared Nácar rig height.
# Align the face with the Nácar rig's +Y forward convention.
body.data.transform(Matrix.Rotation(math.pi,4,'Z'))
coords=[v.co.copy() for v in body.data.vertices]
low=Vector(tuple(min(v[i] for v in coords) for i in range(3)))
high=Vector(tuple(max(v[i] for v in coords) for i in range(3)))
scale=2.18/(high.z-low.z)
center=(low+high)*.5
body.data.transform(Matrix.Translation(Vector((-center.x*scale,-center.y*scale,-low.z*scale))) @ Matrix.Scale(scale,4))
for p in body.data.polygons: p.use_smooth=True
mat=rig.make_material('Nacre / anatomy clay study',(.55,.33,.23),0,.5)
body.data.materials.clear()
body.data.materials.append(mat)
arm=rig.build_armature()
arm.name='Nacar_Anatomy_Rig'

def distance(point,a,b):
    direction=b-a
    t=max(0,min(1,(point-a).dot(direction)/max(direction.length_squared,1e-9)))
    return (point-(a+t*direction)).length

bones=[b for b in arm.data.bones if b.name not in ('root','eye.L','eye.R')]
groups={b.name:body.vertex_groups.new(name=b.name) for b in bones}
for v in body.data.vertices:
    ranked=sorted((distance(v.co,b.head_local,b.tail_local),b.name) for b in bones)[:4]
    weights=[1/(d+.035)**4 for d,_ in ranked]
    total=sum(weights)
    for (_,name),weight in zip(ranked,weights):
        groups[name].add([v.index],weight/total,'REPLACE')
body.parent=arm
modifier=body.modifiers.new('Nacar deformation study','ARMATURE')
modifier.object=arm
modifier.use_deform_preserve_volume=True
arm['status']='Study: automatic weights require joint and pose review'
body['source']='MakeHuman base body CC0, filtered to body group'
bpy.ops.object.select_all(action='DESELECT')
arm.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=str(output/'nacar-anatomy-rig-study.blend'))
print('NACAR_ANATOMY_STUDY_SAVED',len(body.data.vertices),len(bones))
