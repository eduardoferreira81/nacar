"""Recolor the licensed base's PBR albedo for Nácar. Requires Pillow."""
import json, struct, io
from pathlib import Path
from PIL import Image
root=Path(__file__).resolve().parents[1]
src=root/'Assets/Art/Characters/Nemi/Source/knight-cc0.glb'
out=root/'Assets/Resources/Characters/Models/NemiFinal'
blob=src.read_bytes(); n=struct.unpack_from('<I',blob,12)[0]
j=json.loads(blob[20:20+n]); start=20+n+8
for image in j['images']:
 view=j['bufferViews'][image['bufferView']]
 data=blob[start+view.get('byteOffset',0):start+view.get('byteOffset',0)+view['byteLength']]
 im=Image.open(io.BytesIO(data)).convert('RGB')
 name=image['name']
 if name=='rig_basecolor':
  px=im.load()
  for y in range(im.height):
   for x in range(im.width):
    r,g,b=px[x,y]
    # Shift neutral steel toward deep sea teal, retaining warm skin and gold.
    neutral=max(0,1-(max(r,g,b)-min(r,g,b))/48)
    strength=neutral*.70 if min(r,g,b)>40 else 0
    px[x,y]=(int(r*(1-.54*strength)),int(g*(1-.08*strength)),int(min(255,b*(1+.02*strength))))
  im.save(out/'NemiAlbedo.png')
 elif name=='rig_normal': im.save(out/'NemiNormal.png')
 elif 'metallic' in name:
  _,rough,metal=im.split()
  smooth=rough.point(lambda v:255-v)
  Image.merge('RGBA',(metal,metal,metal,smooth)).save(out/'NemiMetalSmooth.png')
print('PBR maps ready')


