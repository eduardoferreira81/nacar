"""Recolor the licensed base's PBR albedo for Nácar. Requires Pillow and NumPy."""
import io
import json
import struct
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1]
src = root / 'Assets/Art/Characters/Nemi/Source/knight-cc0.glb'
out = root / 'Assets/Resources/Characters/Models/NemiFinal'
blob = src.read_bytes()
n = struct.unpack_from('<I', blob, 12)[0]
document = json.loads(blob[20:20+n])
start = 20+n+8
for image in document['images']:
    view = document['bufferViews'][image['bufferView']]
    data = blob[start+view.get('byteOffset', 0):start+view.get('byteOffset', 0)+view['byteLength']]
    im = Image.open(io.BytesIO(data)).convert('RGB')
    name = image['name']
    if name == 'rig_basecolor':
        pixels = np.asarray(im).astype(np.float32)
        r, g, b = np.moveaxis(pixels, -1, 0)
        neutral = np.clip(1-(pixels.max(axis=2)-pixels.min(axis=2))/48, 0, 1)
        strength = neutral * .70 * (pixels.min(axis=2) > 40)
        result = pixels * np.stack([1-.54*strength, 1-.08*strength, 1+.02*strength], axis=2)
        mask = Image.new('L', im.size)
        draw = ImageDraw.Draw(mask)
        w, h = im.size
        for tri in json.loads((root / 'Tools/NemiHeadUV.json').read_text(encoding='utf-8')):
            draw.polygon([(u*(w-1), (1-v)*(h-1)) for u, v in tri], fill=255)
        # Restrict the auburn-to-chestnut change to the head and exclude skin and gold.
        hair = np.asarray(mask).astype(np.float32)/255
        hair *= np.clip((r-g-28)/25, 0, 1) * np.clip((g-b-13)/20, 0, 1)
        hair *= np.clip((175-g)/35, 0, 1)
        chestnut = pixels * np.array([.42, .50, .64], dtype=np.float32)
        result = result*(1-hair[..., None])+chestnut*hair[..., None]
        Image.fromarray(np.uint8(np.clip(result, 0, 255))).save(out / 'NemiAlbedo.png')
    elif name == 'rig_normal':
        im.save(out / 'NemiNormal.png')
    elif 'metallic' in name:
        _, rough, metal = im.split()
        Image.merge('RGBA', (metal, metal, metal, rough.point(lambda v: 255-v))).save(out / 'NemiMetalSmooth.png')
print('PBR maps ready')
