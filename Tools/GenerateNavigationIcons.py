from pathlib import Path
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Assets/Resources/UI/Navigation'
OUT.mkdir(parents=True,exist_ok=True)
S=4
gold=(232,193,119,255)
def line(d,pts,w=3):
    d.line([(x*S,y*S) for x,y in pts],fill=gold,width=w*S,joint='curve')
def circle(d,x,y,r,w=3):
    d.ellipse(((x-r)*S,(y-r)*S,(x+r)*S,(y+r)*S),outline=gold,width=w*S)
def diamond(d,x,y,r):
    line(d,[(x,y-r),(x+r,y),(x,y+r),(x-r,y),(x,y-r)],2)
for name in ['bastion','crew','summon','armory','expedition','codex']:
    im=Image.new('RGBA',(64*S,64*S))
    d=ImageDraw.Draw(im)
    if name=='bastion':
        line(d,[(9,49),(55,49),(55,54),(9,54),(9,49),(14,45),(14,26),(21,20),(28,26),(28,45)])
        line(d,[(36,45),(36,18),(43,11),(50,18),(50,45)])
        line(d,[(18,45),(18,35),(24,35),(24,45)])
    elif name=='crew':
        circle(d,32,19,8); circle(d,15,25,5); circle(d,49,25,5)
        line(d,[(18,49),(20,39),(26,32),(38,32),(44,39),(46,49),(18,49)])
        line(d,[(6,45),(8,36),(14,33),(19,34)]); line(d,[(58,45),(56,36),(50,33),(45,34)])
    elif name=='summon':
        circle(d,32,32,21); circle(d,32,32,15,2)
        diamond(d,32,32,12); line(d,[(32,5),(32,11)]); line(d,[(32,53),(32,59)])
    elif name=='armory':
        line(d,[(13,12),(19,12),(47,42),(43,46),(13,17),(13,12)])
        line(d,[(51,12),(45,12),(17,42),(21,46),(51,17),(51,12)])
        line(d,[(14,37),(27,50)]); line(d,[(37,50),(50,37)])
        line(d,[(20,45),(12,53)]); line(d,[(44,45),(52,53)])
    elif name=='expedition':
        circle(d,32,32,22); diamond(d,32,32,16)
        line(d,[(32,5),(32,11)]); line(d,[(32,53),(32,59)])
        line(d,[(5,32),(10,32)]); line(d,[(54,32),(59,32)])
    else:
        line(d,[(8,15),(20,13),(31,19),(31,51),(20,45),(8,47),(8,15)])
        line(d,[(56,15),(44,13),(33,19),(33,51),(44,45),(56,47),(56,15)])
        line(d,[(13,23),(22,22),(27,25)]); line(d,[(38,25),(43,22),(51,23)])
    im.resize((64,64),Image.Resampling.LANCZOS).save(OUT/(name+'.png'))
