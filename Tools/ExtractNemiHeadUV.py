"""Run in Blender from any directory to export the head UV region for texture editing."""
import bpy
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(root / 'Assets/Art/Characters/Nemi/Source/knight-cc0.glb'))
obj = next(o for o in bpy.context.scene.objects if o.type == 'MESH' and o.name != 'Icosphere')
mesh = obj.data
mesh.calc_loop_triangles()
uv = mesh.uv_layers.active.data
triangles = []
for tri in mesh.loop_triangles:
    p = obj.matrix_world @ tri.center
    if p.z > 1.49 and (p.z > 1.645 or p.y > .045 or abs(p.x) > .105):
        triangles.append([[uv[l].uv.x, uv[l].uv.y] for l in tri.loops])
destination = root / 'Tools/NemiHeadUV.json'
destination.write_text(json.dumps(triangles, separators=(',', ':')), encoding='utf-8')
print('NEMI_HEAD_UV_READY', destination)
