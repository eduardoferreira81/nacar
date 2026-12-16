"""Generate original, seamless pearlstone and panoramic sky textures (numpy, Pillow)."""
from pathlib import Path
import argparse
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[1] / 'Assets' / 'Resources' / 'Environments' / 'Vigilia'
ROOT.mkdir(parents=True, exist_ok=True)
parser = argparse.ArgumentParser()
parser.add_argument('--pearlstone-only', action='store_true',
                    help='regenerate only the Vigilia pearlstone color and normal maps')
PEARLSTONE_ONLY = parser.parse_args().pearlstone_only
rng = np.random.default_rng(2814)

def noise(w, h, nx, ny):
    grid = rng.random((ny, nx))
    x = np.arange(w) * nx / w
    y = np.arange(h) * ny / h
    ix, iy = x.astype(int), y.astype(int)
    fx, fy = x-ix, y-iy
    fx, fy = fx*fx*(3-2*fx), fy*fy*(3-2*fy)
    a = grid[iy[:,None] % ny, ix[None,:] % nx]
    b = grid[iy[:,None] % ny, (ix[None,:]+1) % nx]
    c = grid[(iy[:,None]+1) % ny, ix[None,:] % nx]
    d = grid[(iy[:,None]+1) % ny, (ix[None,:]+1) % nx]
    return (a*(1-fx)+b*fx)*(1-fy[:,None])+(c*(1-fx)+d*fx)*fy[:,None]

def save(name, rgb):
    if PEARLSTONE_ONLY and name not in {'vigilia-pearlstone-color.png', 'vigilia-pearlstone-normal.png'}:
        return
    Image.fromarray(np.uint8(np.clip(rgb, 0, 1)*255), 'RGB').save(ROOT/name)

w=h=1024
u,v=np.meshgrid(np.arange(w)/w,np.arange(h)/h)
n=sum(noise(w,h,s,s)*a for s,a in [(4,.48),(8,.25),(16,.14),(32,.08),(64,.05)])
vein=np.exp(-np.abs(np.sin(2*np.pi*(u*3+v*2+n*1.8)))*22)
shimmer=np.sin(2*np.pi*(u*2-v*3+n*1.3))
grain=noise(w,h,160,160)-.5
# The mesh supplies the cut joints and bevels. Keep the texture on each face
# as continuous mineral variation so it doesn't print a second paving grid.
clouding=noise(w,h,12,12)*.55+noise(w,h,48,48)*.30+noise(w,h,128,128)*.15
fissure=np.exp(-np.abs(np.sin(2*np.pi*(u*5-v*3+n*3.2+clouding*.28)))*65)
base=np.stack([.49+.24*n+.045*shimmer, .49+.24*n+.040*shimmer, .49+.25*n+.026*shimmer],axis=-1)
base+=(clouding[...,None]-.5)*np.array([.15,.14,.12])
base+=vein[...,None]*np.array([.14,.115,.075])+grain[...,None]*.055
base-=fissure[...,None]*np.array([.10,.095,.085])
save('vigilia-pearlstone-color.png',base)
height=n*.15+vein*.012+grain*.013-fissure*.012
dx=(np.roll(height,-1,1)-np.roll(height,1,1))*9
dy=(np.roll(height,-1,0)-np.roll(height,1,0))*9
normal=np.stack([-dx,-dy,np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
save('vigilia-pearlstone-normal.png',normal*.5+.5)

w,h=2048,1024
u,v=np.meshgrid(np.arange(w)/w,np.arange(h)/h)
# Equirectangular horizon lies at v=.5. Clouds are layered above and below it.
alt=(.5-v)*2
warm=np.maximum(0,np.cos((u-.72)*2*np.pi))**16
haze=np.exp(-np.abs(alt)*3.8)
top=np.array([.10,.27,.43]); horizon=np.array([.53,.70,.75]); low=np.array([.18,.36,.48])
t=np.clip(np.abs(alt)*1.5,0,1)[...,None]
sky=horizon*(1-t)+np.where((alt>0)[...,None],top,low)*t
sky+=warm[...,None]*haze[...,None]*np.array([.31,.13,.035])
cloud=sum(noise(w,h,s,s//2)*a for s,a in [(12,.34),(24,.24),(48,.18),(96,.12),(192,.075),(384,.045)])
band=np.exp(-((alt+.20)/.24)**4)
opacity=np.clip((cloud-.45)*7.5,0,1)*band*.92
# Light the upper contours and retain cool shadow beneath the cloud banks.
edge_light=np.clip((cloud-np.roll(cloud,5,axis=0))*9+.48,0,1)
cloudcolor=np.stack([.46+.37*edge_light+.13*warm,.59+.29*edge_light+.045*warm,
                     .67+.23*edge_light-.06*warm],axis=-1)
sky=sky*(1-opacity[...,None])+cloudcolor*opacity[...,None]
sun=np.exp(-(((u-.72)/.009)**2+((v-.47)/.018)**2)*2)
sky=sky*(1-sun[...,None])+np.array([1.,.86,.60])*sun[...,None]
save('vigilia-sky-panorama.png',sky)

# Shared slate surface for the two long routes. Keep joints irregular and quiet.
w=h=1024
u,v=np.meshgrid(np.arange(w)/w,np.arange(h)/h)
n=sum(noise(w,h,s,s)*a for s,a in [(4,.46),(8,.27),(16,.15),(32,.08),(64,.04)])
vein=np.exp(-np.abs(np.sin(2*np.pi*(u*4-v*2+n*2.5)))*30)
row=np.floor(v*5); sx=(u*4+(row%2)*.5)%1; sy=(v*5)%1
edge=np.minimum(np.minimum(sx,1-sx),np.minimum(sy,1-sy))
grout=np.clip((.014-edge)*65,0,1)
slate=np.stack([.35+.19*n,.40+.18*n,.44+.18*n],axis=-1)
slate+=vein[...,None]*np.array([.08,.09,.10])
slate*=1-grout[...,None]*.24
save('nacar-slate-color.png',slate)
