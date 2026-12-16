"""Draw original engraved navigation icons for battle controls."""
from pathlib import Path
from PIL import Image, ImageDraw
import math

out=Path(__file__).resolve().parents[1]/'Assets/Resources/UI/Battle'
out.mkdir(parents=True,exist_ok=True)
S=256
gold=(235,192,111,255)
light=(130,229,222,255)
dark=(41,79,85,255)
for name in ('Strike','Skill','Tactic','Guard'):
    im=Image.new('RGBA',(S,S))
    d=ImageDraw.Draw(im)
    def line(points,color=gold,width=5):
        d.line(points,fill=color,width=width,joint='curve')
    def poly(points,color=gold):
        d.polygon(points,fill=color)
    def ring(x,y,r,color=gold,width=4):
        d.ellipse((x-r,y-r,x+r,y+r),outline=color,width=width)
    ring(128,128,104,gold,4)
    ring(128,128,94,dark,3)
    for i in range(12):
        a=math.tau*i/12
        line([(128+r*math.cos(a),128+r*math.sin(a)) for r in (97,103)],light,3)
    if name=='Strike':
        poly([(79,174),(91,144),(157,66),(181,58),(174,83),(110,155)],gold)
        line([(96,145),(164,76)],dark,4)
        line([(73,142),(112,179)],light,7)
        line([(90,162),(70,190)],gold,9)
    elif name=='Skill':
        ring(128,128,49,gold,5)
        poly([(128,67),(140,110),(183,128),(140,141),(128,190),(115,141),(73,128),(115,110)],light)
        poly([(128,96),(140,128),(128,157),(116,128)],gold)
        line([(80,91),(100,102)],gold,4)
        line([(156,153),(176,165)],gold,4)
    elif name=='Tactic':
        ring(128,128,52,gold,4)
        for a in (0,math.pi/2,math.pi,3*math.pi/2):
            x,y=math.cos(a),math.sin(a)
            poly([(128+65*x,128+65*y),(128+24*x-12*y,128+24*y+12*x),
                  (128+34*x,128+34*y),(128+24*x+12*y,128+24*y-12*x)],light)
        ring(128,128,12,gold,5)
    else:
        poly([(128,67),(182,86),(176,143),(157,171),(128,191),(99,171),(80,143),(74,86)],gold)
        poly([(128,76),(172,92),(166,140),(150,164),(128,179),(106,164),(90,140),(84,92)],dark)
        line([(128,87),(128,169)],light,6)
        line([(96,111),(128,122),(160,111)],gold,5)
    im.resize((128,128),Image.Resampling.LANCZOS).save(out/(name+'.png'))
