using System.Collections.Generic;
using UnityEngine;

public static class NacarNameplateLayout
{
    // Canvas-local coordinates, with a small gap between adjacent plates.
    public static Vector2 Place(Vector2 desired,Vector2 size,Rect bounds,List<Rect> occupied)
    {
        Vector2 half=size*.5f;
        float minX=bounds.xMin+half.x,maxX=bounds.xMax-half.x;
        float minY=bounds.yMin+half.y,maxY=bounds.yMax-half.y;
        Vector2 Clamp(Vector2 p)=>new Vector2(Mathf.Clamp(p.x,minX,maxX),Mathf.Clamp(p.y,minY,maxY));
        Rect Box(Vector2 p)=>new Rect(p-half-Vector2.one*2,size+Vector2.one*4);
        Vector2 origin=Clamp(desired);
        // Prefer a vertical adjustment so the label remains above its actor.
        for(int step=0;step<=12;step++)
        {
            for(int direction=0;direction<(step==0?1:2);direction++)
            {
                float sign=direction==0?1f:-1f;
                Vector2 p=Clamp(origin+Vector2.up*(sign*step*(size.y+5)));
                Rect box=Box(p);
                bool overlaps=false;
                for(int i=0;i<occupied.Count;i++)
                    if(occupied[i].Overlaps(box)) { overlaps=true; break; }
                if(!overlaps) { occupied.Add(box); return p; }
            }
        }
        occupied.Add(Box(origin));
        return origin;
    }
}
