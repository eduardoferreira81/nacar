"""Generate the original brass and sea-glass trim for Nácar controls."""
from PIL import Image, ImageDraw
from pathlib import Path

scale=4
im=Image.new("RGBA",(360*scale,72*scale))
d=ImageDraw.Draw(im)
def poly(points,color):
    d.polygon([(x*scale,y*scale) for x,y in points],fill=color)
def line(points,color,width=1):
    d.line([(x*scale,y*scale) for x,y in points],fill=color,width=round(width*scale),joint="curve")
# The middle stays transparent so the control supplies its own state color.
outline=[(9,2),(351,2),(358,9),(358,63),(351,70),(9,70),(2,63),(2,9),(9,2)]
line(outline,(49,35,24,255),3)
line(outline,(181,131,66,255),1.6)
line([(11,5),(349,5)],(255,219,144,235),1)
line([(11,67),(349,67)],(119,83,43,255),1.4)
line([(8,11),(8,61)],(88,67,40,230))
line([(352,11),(352,61)],(88,67,40,230))
for x in (9,351):
    for y in (12,60):
        poly([(x,y-4),(x+4,y),(x,y+4),(x-4,y)],(202,153,79,255))
        poly([(x,y-2),(x+2,y),(x,y+2),(x-2,y)],(100,202,190,255))
im.resize((360,72),Image.Resampling.LANCZOS).save("Assets/Resources/UI/nacar-control-trim-v01.png")
