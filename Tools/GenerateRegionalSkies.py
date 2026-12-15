"""Create region-specific equirectangular skies from the original Nácar sky."""
from pathlib import Path
import numpy as np
from PIL import Image

root = Path(__file__).resolve().parents[1] / 'Assets/Resources/Environments/Skies'
root.mkdir(parents=True, exist_ok=True)
source = np.asarray(Image.open(root.parent / 'Vigilia/vigilia-sky-panorama.png').convert('RGB'), dtype=np.float32) / 255
luminance = source @ np.array([.2126, .7152, .0722], dtype=np.float32)
palettes = {
    'agulhas': ([.09, .16, .30], [.65, .67, .83], [.98, .70, .48]),
    'tormentas': ([.09, .10, .24], [.49, .59, .75], [.42, .83, .98]),
    'espiral': ([.13, .21, .25], [.72, .73, .65], [.96, .77, .43]),
}
height, width = luminance.shape
u = np.arange(width, dtype=np.float32)[None, :] / width
v = np.arange(height, dtype=np.float32)[:, None] / height
glow = np.maximum(0, np.cos((u - .72) * 2 * np.pi)) ** 16 * np.exp(-abs(v - .47) * 9)
for name, (dark, light, accent) in palettes.items():
    t = np.clip((luminance - .12) / .76, 0, 1)[..., None]
    rgb = np.array(dark) * (1-t) + np.array(light) * t
    rgb = rgb * (1-glow[..., None] * .7) + np.array(accent) * glow[..., None] * .7
    Image.fromarray(np.uint8(np.clip(rgb, 0, 1)*255), 'RGB').save(root / (name + '.png'))
