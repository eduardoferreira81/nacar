"""Generate seamless neutral surface maps for the original environment materials."""
from pathlib import Path
import numpy as np
from PIL import Image

OUT = Path(__file__).resolve().parents[1] / 'Assets/Resources/Environments/Surfaces'
OUT.mkdir(parents=True, exist_ok=True)
N = 512
rng = np.random.default_rng(41907)
u, v = np.meshgrid(np.arange(N)/N, np.arange(N)/N)


def noise(nx, ny):
    grid = rng.random((ny, nx))
    x, y = u*nx, v*ny
    ix, iy = x.astype(int), y.astype(int)
    fx, fy = x-ix, y-iy
    fx, fy = fx*fx*(3-2*fx), fy*fy*(3-2*fy)
    a, b = grid[iy % ny, ix % nx], grid[iy % ny, (ix+1) % nx]
    c, d = grid[(iy+1) % ny, ix % nx], grid[(iy+1) % ny, (ix+1) % nx]
    return (a*(1-fx)+b*fx)*(1-fy)+(c*(1-fx)+d*fx)*fy


def save(name, data):
    Image.fromarray(np.uint8(np.clip(data, 0, 1)*255)).save(OUT/name)


def surface(name, tone, height, strength):
    save(name+'-color.png', np.repeat(tone[..., None], 3, axis=2))
    dx = (np.roll(height, -1, 1)-np.roll(height, 1, 1))*strength
    dy = (np.roll(height, -1, 0)-np.roll(height, 1, 0))*strength
    normal = np.stack([-dx, -dy, np.ones_like(dx)], axis=-1)
    normal /= np.linalg.norm(normal, axis=-1)[..., None]
    save(name+'-normal.png', normal*.5+.5)


broad = .55*noise(5, 5)+.30*noise(12, 12)+.15*noise(32, 32)
fine = noise(180, 180)-.5
scratches = np.maximum(0, noise(12, 240)-.70)**2
patina = np.clip((broad-.58)*5, 0, 1)
surface('brass', .89-.15*patina+fine*.035-scratches*.35,
        broad*.04+fine*.012-scratches*.08, 9)

broad = .6*noise(5, 5)+.4*noise(16, 16)
vein = np.exp(-np.abs(np.sin(2*np.pi*(u*3+v*2+broad*1.5)))*30)
surface('enamel', .87+.07*broad+.055*vein,
        broad*.025+vein*.006, 10)

warp = np.sin(2*np.pi*u*96)
weft = np.sin(2*np.pi*v*96)
weave = (warp+weft)*.5
surface('cloth', .86+.055*weave+.045*noise(8, 8),
        weave*.024+noise(64, 64)*.012, 7)

rock = .45*noise(4, 4)+.30*noise(12, 12)+.15*noise(32, 32)+.10*noise(96, 96)
grain = noise(200, 200)-.5
strata = np.exp(-np.abs(np.sin(2*np.pi*(v*5+rock*1.4)))*24)
surface('basalt', .76+.20*rock+.045*strata+grain*.06,
        rock*.14+strata*.012+grain*.022, 12)

grain = .55*noise(95, 95)+.45*noise(220, 220)
creases = np.exp(-np.abs(np.sin(2*np.pi*(u*7+v*4+grain*2.5)))*20)
surface('leather', .81+.15*grain-.045*creases,
        grain*.045-creases*.018, 12)
