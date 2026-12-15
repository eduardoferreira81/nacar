"""Generate seamless regional paving albedo and normal maps."""
from pathlib import Path
import numpy as np
from PIL import Image

root=Path(__file__).resolve().parents[1]/"Assets"/"Resources"/"Environments"/"Paving"
root.mkdir(parents=True,exist_ok=True)
n=1024
rng=np.random.default_rng(419)

def noise(cells):
    grid=rng.random((cells,cells))
    q=np.arange(n)*cells/n
    i=q.astype(int); f=q-i; f=f*f*(3-2*f)
    a=grid[i[:,None],i[None,:]]
    b=grid[i[:,None],(i[None,:]+1)%cells]
    c=grid[(i[:,None]+1)%cells,i[None,:]]
    d=grid[(i[:,None]+1)%cells,(i[None,:]+1)%cells]
    return (a*(1-f)+b*f)*(1-f[:,None])+(c*(1-f)+d*f)*f[:,None]

u,v=np.meshgrid(np.arange(n)/n,np.arange(n)/n)
cloud=sum(noise(k)*w for k,w in [(4,.42),(8,.26),(16,.16),(32,.10),(64,.06)])
grain=noise(256)-.5
row=np.floor(v*5)
sx=(u*4+(row%2)*.5)%1
sy=(v*5)%1
edge=np.minimum.reduce([sx,1-sx,sy,1-sy])
joint=np.clip((.017-edge+grain*.007)*85,0,1)
vein=np.exp(-np.abs(np.sin(2*np.pi*(u*3-v*2+cloud*2)))*28)
height=cloud*.07+grain*.009-joint*.06+vein*.008
dx=(np.roll(height,-1,1)-np.roll(height,1,1))*8
dy=(np.roll(height,-1,0)-np.roll(height,1,0))*8
normal=np.stack([-dx,-dy,np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
def save(name,data):
    Image.fromarray(np.uint8(np.clip(data,0,1)*255),"RGB").save(root/name)
save("paving-normal.png",normal*.5+.5)
for name,base in [("tormentas",(.30,.32,.42)),("espiral",(.49,.44,.34)),("agulhas",(.32,.40,.42))]:
    color=np.array(base)+(cloud[...,None]-.5)*np.array([.24,.23,.22])
    color+=grain[...,None]*.035+vein[...,None]*np.array([.09,.075,.05])
    color*=1-joint[...,None]*.35
    save(name+"-color.png",color)
