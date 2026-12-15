using UnityEngine;

public static class NacarImpactShards
{
    public static int Count(NacarStrikeMotion.Style style,bool charged)
    {
        return charged?(style==NacarStrikeMotion.Style.Fracture?15:11):6;
    }

    // Camera-facing tapered fragments, with a deterministic spread along the hit direction.
    public static Vector3[] Vertices(Vector3 direction,Vector3 cameraForward,NacarStrikeMotion.Style style,bool charged,float progress)
    {
        int count=Count(style,charged);
        var vertices=new Vector3[count*4];
        Vector3 normal=cameraForward.sqrMagnitude>.001f?cameraForward.normalized:Vector3.forward;
        Vector3 axis=Vector3.ProjectOnPlane(direction,normal).normalized;
        if(axis.sqrMagnitude<.001f) axis=Vector3.Cross(normal,Vector3.up).normalized;
        if(axis.sqrMagnitude<.001f) axis=Vector3.right;
        Vector3 side=Vector3.Cross(normal,axis).normalized;
        float t=Mathf.Clamp01(progress);
        for(int i=0;i<count;i++)
        {
            float angle=(i*2.399963f)+(style==NacarStrikeMotion.Style.Fracture?.4f:0f);
            Vector3 ray=axis*Mathf.Cos(angle)+side*Mathf.Sin(angle);
            float spread=(charged?1.25f:.78f)*(.62f+(i%4)*.14f);
            Vector3 center=ray*(.10f+spread*(1f-(1f-t)*(1f-t)));
            Vector3 width=Vector3.Cross(normal,ray)*(.045f*(charged?1.3f:1f)*(1f-t));
            Vector3 length=ray*(.18f+(i%3)*.055f)*(1f-t);
            int v=i*4;
            vertices[v]=center-length;
            vertices[v+1]=center+width;
            vertices[v+2]=center+length;
            vertices[v+3]=center-width;
        }
        return vertices;
    }

    public static int[] Triangles(int count)
    {
        var indices=new int[count*6];
        for(int i=0;i<count;i++)
        {
            int v=i*4,k=i*6;
            indices[k]=v; indices[k+1]=v+1; indices[k+2]=v+2;
            indices[k+3]=v; indices[k+4]=v+2; indices[k+5]=v+3;
        }
        return indices;
    }
}
