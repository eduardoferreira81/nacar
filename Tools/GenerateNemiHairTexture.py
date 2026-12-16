"""Generate a strand-direction albedo and normal for the sculpted locks."""
from pathlib import Path
import numpy as np
from PIL import Image

out=Path(__file__).resolve().parents[1]/'Assets/Resources/Characters/Models/NemiFinal'
y,x=np.mgrid[0:512,0:512]/512
wave=x+.008*np.sin(y*6*np.pi)+.004*np.sin(y*14*np.pi+x*8*np.pi)
strand=(np.sin(wave*2*np.pi*48)*.45+np.sin(wave*2*np.pi*83)*.20+
        np.sin(wave*2*np.pi*17)*.35)
shine=.5+.5*np.cos((y-.28)*np.pi*3)
value=np.clip(.76+.16*strand+.13*shine,0,1)
rgb=np.stack([.32*value,.14*value,.075*value],axis=-1)
Image.fromarray(np.uint8(rgb*255)).save(out/'NemiStrands.png')
dx=(np.roll(strand,1,1)-np.roll(strand,-1,1))*.20
normal=np.stack([dx,np.zeros_like(dx),np.ones_like(dx)],axis=-1)
normal/=np.linalg.norm(normal,axis=-1)[...,None]
Image.fromarray(np.uint8((normal*.5+.5)*255)).save(out/'NemiStrandsNormal.png')
