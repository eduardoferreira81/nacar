"""Generate a seamless woven mantle texture and tangent-space normal map."""
from pathlib import Path
import numpy as np
from PIL import Image

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Characters/Models/NemiFinal'
y,x=np.mgrid[0:512,0:512]/512
warp=np.cos(2*np.pi*x*64)
weft=np.cos(2*np.pi*y*64)
over=np.cos(2*np.pi*x*32)*np.cos(2*np.pi*y*32)
height=(warp*(.5+.25*over)+weft*(.5-.25*over))
variation=height*.035
rgb=np.stack([.075+variation*.45,.31+variation,.33+variation],axis=-1)
Image.fromarray(np.uint8(np.clip(rgb,0,1)*255)).save(out/'NemiWeave.png')
ivory=np.stack([.82+variation,.76+variation,.63+variation*.8],axis=-1)
Image.fromarray(np.uint8(np.clip(ivory,0,1)*255)).save(out/'NemiCoatWeave.png')
dx=(np.roll(height,1,1)-np.roll(height,-1,1))*.32
dy=(np.roll(height,1,0)-np.roll(height,-1,0))*.32
normal=np.stack([dx,dy,np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
Image.fromarray(np.uint8((normal*.5+.5)*255)).save(out/'NemiWeaveNormal.png')
