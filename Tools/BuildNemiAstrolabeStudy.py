"""Nemi: estudo de instrumento cartográfico articulado, independente do corpo."""
import bpy, math, sys
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Tools'))
import GenerateEshiraRigged as g
g.reset_scene()
bpy.context.preferences.filepaths.save_version=0
g.MATS.update({
 'bronze':g.make_material('Nácar / bronze patinado',(.34,.17,.061),.8,.3),
 'edge':g.make_material('Nácar / latão polido',(.67,.42,.16),.8,.24),
 'wood':g.make_material('Nácar / madeira de maré',(.073,.032,.019),.05,.47),
 'stone':g.make_material('Nácar / pérola de maré',(.025,.45,.40),.25,.18,(.015,.25,.20)),
 'dark':g.make_material('Nácar / esmalte',(.015,.065,.067),.45,.32)
})
parts=[]
def tube(name,pts,r,mat):
 o=g.curved_tube(name,pts,r,mat,'hand.R'); parts.append(o); return o
def ring(name,r,z,tilt,mat,thick):
 pts=[(r*math.cos(a)*math.cos(tilt),r*math.cos(a)*math.sin(tilt),z+r*math.sin(a)) for a in [math.tau*i/64 for i in range(65)]]
 return tube(name,pts,thick,mat)
tube('Haste entalhada',[(0,0,z) for z in (-1.1,-.8,0,.7,.88)],.035,'wood')
for i in range(12):
 a=math.tau*i/12
 pts=[(.035*math.cos(a+z*2),.035*math.sin(a+z*2),z) for z in [-1.02+j*1.8/60 for j in range(61)]]
 tube('Entalhe helicoidal',pts,.003,'bronze')
for z in [-1.08,-.89,-.25,-.18,.18,.7,.81]:
 pts=[(.042*math.cos(math.tau*i/32),.042*math.sin(math.tau*i/32),z) for i in range(33)]
 tube('Virola',pts,.012,'edge')
for r,tilt,mat in [(.25,0,'edge'),(.215,.5,'bronze'),(.17,-.6,'edge')]:
 ring('Esfera armilar',r,1.08,tilt,mat,.012)
for i in range(24):
 a=math.tau*i/24
 tube('Graduação',[(r*math.cos(a),0,1.08+r*math.sin(a)) for r in (.218,.245)],.004,'edge')
parts.append(g.sphere('Pérola central',(0,0,1.08),(.085,.085,.11),'stone','hand.R'))
parts.append(g.sphere('Contrapeso',(0,0,-1.13),(.054,.054,.082),'bronze','hand.R'))
# Eight radial mounts and a compass rose frame the central pearl.
for i in range(8):
 a=math.tau*i/8
 def radial(r,y=0):
  return (r*math.cos(a),y,1.08+r*math.sin(a))
 tube('Raio da rosa', [radial(r,-.012) for r in (.095,.135,.17)],.006,'edge')
 parts.append(g.sphere('Cravação',radial(.25),(.018,.018,.018),'bronze','hand.R',12,8))
# Engraved grip with alternating collars and small pearl studs.
for i in range(6):
 z=-.14+i*.047
 pts=[(.039*math.cos(math.tau*j/32),.039*math.sin(math.tau*j/32),z) for j in range(33)]
 tube('Anel do punho',pts,.005,'edge')
for side in (-1,1):
 parts.append(g.sphere('Cravação do punho',(side*.037,0,0),(.011,.012,.024),'stone','hand.R',12,8))
bpy.ops.object.select_all(action='DESELECT')
for o in parts: o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]
bpy.ops.object.join()
obj=bpy.context.object; obj.name='Nemi | Astrolábio de marés'
out=root/'Assets/Art/Studies/BlenderStudioBase'
bpy.ops.wm.save_as_mainfile(filepath=str(out/'nemi-astrolabe-study.blend'))
print('ASTROLABE_SAVED')
