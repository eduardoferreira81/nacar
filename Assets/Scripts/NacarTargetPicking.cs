using UnityEngine;

public static class NacarTargetPicking
{
    // Screen coordinates use Unity's bottom-left origin.
    public static float MinimumSize(float screenHeight,float dpi)
    {
        float physical=dpi>0f && !float.IsInfinity(dpi) && !float.IsNaN(dpi)?dpi*0.28f:0f;
        return Mathf.Clamp(Mathf.Max(screenHeight*.075f,physical),32f,Mathf.Max(32f,screenHeight*.20f));
    }

    public static Rect Expand(Rect bounds,float minimum)
    {
        float width=Mathf.Max(bounds.width,minimum),height=Mathf.Max(bounds.height,minimum);
        return new Rect(bounds.center.x-width*.5f,bounds.center.y-height*.5f,width,height);
    }

    // Prefer the visible body, then the nearest expanded touch area.
    public static float Score(Vector2 point,Rect body,float minimum)
    {
        Rect hit=Expand(body,minimum);
        if(!hit.Contains(point)) return float.PositiveInfinity;
        float dx=Mathf.Max(body.xMin-point.x,0f,point.x-body.xMax);
        float dy=Mathf.Max(body.yMin-point.y,0f,point.y-body.yMax);
        float outside=dx*dx+dy*dy;
        return outside*4f+(point-body.center).sqrMagnitude*.01f;
    }

    public static bool Project(Camera camera,Bounds bounds,out Rect rect)
    {
        rect=new Rect();
        if(camera==null) return false;
        Vector3 center=bounds.center,extent=bounds.extents;
        float minX=float.PositiveInfinity,minY=minX,maxX=float.NegativeInfinity,maxY=maxX;
        for(int i=0;i<8;i++)
        {
            Vector3 corner=center+Vector3.Scale(extent,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
            Vector3 p=camera.WorldToScreenPoint(corner);
            if(p.z<=camera.nearClipPlane) continue;
            minX=Mathf.Min(minX,p.x); minY=Mathf.Min(minY,p.y);
            maxX=Mathf.Max(maxX,p.x); maxY=Mathf.Max(maxY,p.y);
        }
        if(float.IsInfinity(minX)) return false;
        rect=Rect.MinMaxRect(minX,minY,maxX,maxY);
        return true;
    }
}
