"""Generate the original Vigília sky panorama with layered, seamless cloud banks."""
from pathlib import Path
import numpy as np
from PIL import Image

OUT = Path(__file__).resolve().parents[1] / 'Assets/Resources/Environments/Vigilia/vigilia-sky-panorama.png'
W, H = 2048, 1024
rng = np.random.default_rng(47103)


def noise(nx, ny):
    grid = rng.random((ny, nx), dtype=np.float32)
    x = np.arange(W, dtype=np.float32)*nx/W
    y = np.arange(H, dtype=np.float32)*ny/H
    ix, iy = x.astype(int), y.astype(int)
    fx, fy = x-ix, y-iy
    fx = (fx*fx*(3-2*fx)).astype(np.float32)[None, :]
    fy = (fy*fy*(3-2*fy)).astype(np.float32)[:, None]
    a = grid[iy[:, None] % ny, ix[None, :] % nx]
    b = grid[iy[:, None] % ny, (ix[None, :]+1) % nx]
    c = grid[(iy[:, None]+1) % ny, ix[None, :] % nx]
    d = grid[(iy[:, None]+1) % ny, (ix[None, :]+1) % nx]
    return (a*(1-fx)+b*fx)*(1-fy)+(c*(1-fx)+d*fx)*fy


u = np.arange(W, dtype=np.float32)[None, :]/W
alt = 1-2*np.arange(H, dtype=np.float32)[:, None]/H
warm = np.maximum(0, np.cos((u-.72)*2*np.pi))**12
haze = np.exp(-np.abs(alt)*4)
blend = np.clip(np.abs(alt)*1.35, 0, 1)
sky = np.empty((H, W, 3), dtype=np.float32)
for channel, (horizon, upper, lower, sunlight) in enumerate(zip(
        (.57,.72,.77), (.10,.28,.45), (.20,.37,.48), (.24,.11,.025))):
    sky[:, :, channel] = horizon*(1-blend)+np.where(alt > 0, upper, lower)*blend+warm*haze*sunlight

# Larger banks establish depth, with smaller billows along the illuminated rims.
bank = sum(noise(x,y)*weight for x,y,weight in (
    (24,18,.31),(48,36,.23),(96,72,.17),(192,144,.12),
    (384,288,.085),(768,576,.055),(1024,768,.03)))
band = np.exp(-((alt+.17)/.26)**4)
density = np.clip((bank-.435)*10, 0, 1)*band
density = density*density*(3-2*density)
light = np.clip(.58+(bank-np.roll(bank, 4, axis=0))*15+(bank-.5)*.65, 0, 1)
for channel, (shade, lit, gold) in enumerate(zip((.34,.46,.54),(.83,.88,.88),(.12,.065,-.025))):
    cloud = shade+(lit-shade)*light+warm*gold
    sky[:, :, channel] = sky[:, :, channel]*(1-density*.92)+cloud*density*.92

# Thin, high streaks leave open sky between the lower banks.
wisps = (noise(72,160)*.55+noise(144,320)*.30+noise(288,640)*.15)
opacity = np.clip((wisps-.65)*3, 0, .24)*np.exp(-((alt-.26)/.23)**2)
for channel, value in enumerate((.82,.87,.88)):
    sky[:, :, channel] = sky[:, :, channel]*(1-opacity)+value*opacity

sun = np.exp(-(((u-.72)/.009)**2+((alt-.06)/.018)**2)*2)
for channel, value in enumerate((1,.88,.64)):
    sky[:, :, channel] = sky[:, :, channel]*(1-sun)+value*sun
Image.fromarray(np.uint8(np.clip(sky,0,1)*255), 'RGB').save(OUT)
