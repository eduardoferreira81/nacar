"""Extract Blender Studio CC0 human base. Pass bundle .blend path after --."""
import bpy, sys, math
from pathlib import Path
from mathutils import Vector, Matrix
source=Path(sys.argv[sys.argv.index('--')+1]).resolve()
root=Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(source))
names=['GEO-body_female_realistic','GEO-body_female_realistic.eye.L','GEO-body_female_realistic.eye.R']
deps=bpy.context.evaluated_depsgraph_get()
objects=[]
for name in names:
 src=bpy.data.objects[name]
 ev=src.evaluated_get(deps)
 mesh=src.data.copy()
 transform=src.matrix_world.copy()
 transform.translation.x+=1.3400524854660034
 transform=Matrix.Rotation(math.pi,4,'Z') @ transform
 mesh.transform(transform)
 ob=bpy.data.objects.new(name,mesh)
 bpy.context.collection.objects.link(ob)
 objects.append(ob)
for ob in list(bpy.data.objects):
 if ob not in objects: bpy.data.objects.remove(ob,do_unlink=True)
def material(name,color,rough):
 mat=bpy.data.materials.new(name); mat.use_nodes=True
 p=mat.node_tree.nodes.get('Principled BSDF')
 p.inputs['Base Color'].default_value=(*color,1)
 p.inputs['Roughness'].default_value=rough
 return mat
skin=material('Nácar / base skin study',(.36,.17,.10),.48)
skin.node_tree.nodes.get('Principled BSDF').inputs['Subsurface Weight'].default_value=.12
white=material('Nácar / sclera',(.68,.64,.55),.22)
iris=material('Nácar / iris',(.035,.16,.13),.22)
pupil=material('Nácar / pupil',(.008,.009,.008),.18)
for i,ob in enumerate(objects):
 ob.data.materials.clear(); ob.data.materials.append(skin if i==0 else white)
 for p in ob.data.polygons: p.use_smooth=True
 if i:
  nodes=white.node_tree.nodes; links=white.node_tree.links
  if i==1:
   coord=nodes.new('ShaderNodeTexCoord')
   sep=nodes.new('ShaderNodeSeparateXYZ'); links.new(coord.outputs['Generated'],sep.inputs[0])
   uv=nodes.new('ShaderNodeCombineXYZ'); links.new(sep.outputs['X'],uv.inputs['X']); links.new(sep.outputs['Z'],uv.inputs['Y'])
   dist=nodes.new('ShaderNodeVectorMath'); dist.operation='DISTANCE'; links.new(uv.outputs[0],dist.inputs[0]); dist.inputs[1].default_value=(.5,.5,0)
   ramp=nodes.new('ShaderNodeValToRGB'); links.new(dist.outputs['Value'],ramp.inputs[0])
   cr=ramp.color_ramp; cr.elements.remove(cr.elements[1])
   for j,(pos,col) in enumerate([(0,(.004,.006,.005,1)),(.105,(.004,.006,.005,1)),(.12,(.035,.16,.13,1)),(.22,(.065,.23,.18,1)),(.245,(.012,.045,.038,1)),(.26,(.68,.64,.55,1))]):
    el=cr.elements[0] if j==0 else cr.elements.new(pos); el.position=pos; el.color=col
   front=nodes.new('ShaderNodeMath'); front.operation='GREATER_THAN'; links.new(sep.outputs['Y'],front.inputs[0]); front.inputs[1].default_value=.6
   mix=nodes.new('ShaderNodeMixRGB'); mix.inputs[1].default_value=(.68,.64,.55,1); links.new(front.outputs[0],mix.inputs[0]); links.new(ramp.outputs[0],mix.inputs[2])
   links.new(mix.outputs[0],nodes.get('Principled BSDF').inputs['Base Color'])
bpy.ops.object.select_all(action='DESELECT')
objects[0].select_set(True); bpy.context.view_layer.objects.active=objects[0]
bpy.context.preferences.filepaths.save_version=0
out=root/'Assets/Art/Studies/BlenderStudioBase'
out.mkdir(parents=True,exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'nacar-human-base.blend'))
print('EXTRACTED',[(o.name,len(o.data.vertices)) for o in objects])


