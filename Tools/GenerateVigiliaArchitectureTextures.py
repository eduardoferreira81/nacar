"""Seamless limestone maps for the carved architecture of Vigilia."""
from pathlib import Path
import numpy as np
from PIL import Image

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Environments/Vigilia'
out.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(8642)
size=1024
u,v=np.meshgrid(np.arange(size)/size,np.arange(size)/size)

def noise(cells):
    grid=rng.random((cells,cells))
    x=u*cells; y=v*cells
    ix=x.astype(int); iy=y.astype(int)
    fx=x-ix; fy=y-iy
    fx=fx*fx*(3-2*fx); fy=fy*fy*(3-2*fy)
    a=grid[iy%cells,ix%cells]; b=grid[iy%cells,(ix+1)%cells]
    c=grid[(iy+1)%cells,ix%cells]; d=grid[(iy+1)%cells,(ix+1)%cells]
    return (a*(1-fx)+b*fx)*(1-fy)+(c*(1-fx)+d*fx)*fy

def save(name,data):
    Image.fromarray(np.uint8(np.clip(data,0,1)*255)).save(out/name)

broad=noise(4)*.55+noise(8)*.30+noise(16)*.15
grain=noise(128)*.55+noise(256)*.45
veins=np.exp(-np.abs(np.sin(2*np.pi*(u*3+v*2+broad*1.6)))*28)
pores=np.clip((.28-grain)*5,0,1)**2
color=np.stack([.64+.13*broad,.60+.13*broad,.51+.14*broad],axis=-1)
color+=((grain-.5)*.075-pores*.09)[...,None]
color+=veins[...,None]*np.array([.08,.085,.07])
save('vigilia-limestone-color.png',color)
height=broad*.045+grain*.013-pores*.025+veins*.006
dx=(np.roll(height,-1,1)-np.roll(height,1,1))*12
dy=(np.roll(height,-1,0)-np.roll(height,1,0))*12
normal=np.stack([-dx,-dy,np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
save('vigilia-limestone-normal.png',normal*.5+.5)
