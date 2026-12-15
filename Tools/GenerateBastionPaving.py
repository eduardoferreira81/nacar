"""Generate the original radial pearlstone mosaic for the Bastion plaza."""
from pathlib import Path
import numpy as np
from PIL import Image

folder=Path(__file__).resolve().parents[1]/"Assets/Resources/Environments/Bastion"
folder.mkdir(parents=True,exist_ok=True)
n=1024
rng=np.random.default_rng(907)
x,z=np.meshgrid(np.linspace(-6.9,6.9,n),np.linspace(3.9,-3.9,n))
# Distance in world units keeps the stone courses circular around the beacon.
r=np.hypot(x,z+1.2)
theta=np.arctan2(z+1.2,x)
grain=rng.random((n,n))-.5
def noise(k):
    grid=rng.random((k,k))
    q=np.arange(n)*k/n
    i=q.astype(int); f=q-i; f=f*f*(3-2*f)
    return ((grid[i[:,None],i[None,:]]*(1-f)+grid[i[:,None],(i[None,:]+1)%k]*f)*(1-f[:,None])
      +(grid[(i[:,None]+1)%k,i[None,:]]*(1-f)+grid[(i[:,None]+1)%k,(i[None,:]+1)%k]*f)*f[:,None])
cloud=noise(12)*.52+noise(40)*.30+noise(140)*.18
course=np.floor(r/.48)
count=np.maximum(8,np.floor((course+.5)*np.pi*2*.48/.72/8)*8)
sector=(theta/(2*np.pi)*count+(course%2)*.5)%1
radial=(r/.48)%1
edge=np.minimum(np.minimum(sector,1-sector)*.65,np.minimum(radial,1-radial)*.48)
joint=np.clip((.012-edge+grain*.003)*100,0,1)
tile=np.sin(np.floor(theta/(2*np.pi)*count+(course%2)*.5)*73.13+course*19.17)*.035
inlay=np.zeros_like(r)
for radius in (1.7,2.55,3.45,4.35,5.55):
    inlay=np.maximum(inlay,np.clip((.025-np.abs(r-radius))*90,0,1))
spokes=np.clip((.022-np.abs(np.sin(theta*8))*r/8)*85,0,1)*((r>2.55)&(r<5.55))
inlay=np.maximum(inlay,spokes)
vein=np.exp(-np.abs(np.sin(x*2.4-z*3.1+cloud*8))*34)
color=np.array([.69,.65,.54])+(cloud[...,None]-.5)*np.array([.22,.20,.17])
color+=grain[...,None]*.035+tile[...,None]+vein[...,None]*np.array([.05,.045,.03])
color*=1-joint[...,None]*.42
color=color*(1-inlay[...,None])+np.array([.55,.39,.20])*inlay[...,None]
height=cloud*.035+grain*.006-joint*.035+inlay*.018
dx=(np.roll(height,-1,1)-np.roll(height,1,1))*8
dz=(np.roll(height,-1,0)-np.roll(height,1,0))*8
normal=np.stack([-dx,-dz,np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
def save(name,a):
    Image.fromarray(np.uint8(np.clip(a,0,1)*255),"RGB").save(folder/name)
save("plaza-color.png",color)
save("plaza-normal.png",normal*.5+.5)
