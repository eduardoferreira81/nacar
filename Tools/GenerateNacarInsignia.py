"""Original Nácar compass insignia for the persistent interface."""
from pathlib import Path
from PIL import Image, ImageDraw
import math

out=Path(__file__).resolve().parents[1]/'Assets/Resources/UI/nacar-insignia.png'
im=Image.new('RGBA',(512,512))
d=ImageDraw.Draw(im)
gold=(230,187,109,255)
sea=(115,213,204,255)
ink=(28,66,72,255)
def ring(r,c,w):
    d.ellipse((256-r,256-r,256+r,256+r),outline=c,width=w)
def polar(r,a):
    return (256+r*math.cos(a),256+r*math.sin(a))
d.ellipse((43,43,469,469),fill=ink)
ring(213,gold,7)
ring(196,sea,3)
ring(155,gold,4)
for i in range(48):
    a=math.tau*i/48
    d.line([polar(174 if i%4==0 else 183,a),polar(192,a)],fill=gold,width=4 if i%4==0 else 2)
for i in range(8):
    a=math.tau*i/8-math.pi/2
    r=143 if i%2==0 else 99
    d.polygon([polar(r,a),polar(35,a+.43),polar(14,a),polar(35,a-.43)],fill=sea)
    d.polygon([polar(r,a),polar(35,a+.43),polar(14,a)],fill=gold)
d.polygon([polar(28,-math.pi/2),polar(20,0),polar(28,math.pi/2),polar(20,math.pi)],fill=gold)
im.resize((128,128),Image.Resampling.LANCZOS).save(out)

# Currency pictograms share the interface's brass and sea-glass palette.
for name in ('Shell','Pearl','Energy'):
    icon=Image.new('RGBA',(128,128))
    p=ImageDraw.Draw(icon)
    if name=='Shell':
        p.pieslice((19,17,109,108),180,360,fill=gold,outline=ink,width=3)
        p.polygon([(19,62),(35,81),(48,102),(80,102),(93,81),(109,62)],fill=gold)
        for i in range(7):
            a=math.pi+math.pi*i/6
            p.line([(64,96),(64+42*math.cos(a),62+42*math.sin(a))],fill=ink,width=3)
        p.line([(49,103),(79,103)],fill=sea,width=4)
    elif name=='Pearl':
        p.ellipse((22,22,106,106),fill=gold)
        p.ellipse((27,27,101,101),fill=sea)
        p.ellipse((35,32,66,53),fill=(220,245,232,255))
        p.arc((35,35,94,94),20,110,fill=ink,width=4)
    else:
        p.polygon([(71,12),(30,70),(58,70),(49,116),(100,50),(70,50)],fill=gold)
        p.line([(68,27),(45,61),(68,61),(58,93)],fill=sea,width=4)
    icon.save(out.parent/('nacar-currency-'+name.lower()+'.png'))
