using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Wind-driven pennants along the outside of the Vigília route.
public sealed class NacarVigiliaSails : MonoBehaviour
{
    private Mesh cloth, stitching, spars;
    private Material fabric, thread, brass;
    private Vector3[] rest, stitchRest, moving, stitchMoving;
    private Vector3[] normals, stitchNormals, movingNormals, stitchMovingNormals;
    private float clock, nextUpdate;

    public static void Build(Transform parent)
    {
        var root=new GameObject("Vigília - velas de sinalização");
        root.transform.SetParent(parent,false);
        root.AddComponent<NacarVigiliaSails>().Initialize();
    }

    private void Initialize()
    {
        var template=Resources.Load<Material>("NacarStandard");
        if(template==null) return;
        fabric=new Material(template); fabric.color=new Color(.12f,.34f,.34f);
        fabric.SetFloat("_Metallic",.05f); fabric.SetFloat("_Glossiness",.32f);
        var weave=Resources.Load<Texture2D>("Environments/Surfaces/cloth-normal");
        if(weave!=null)
        {
            fabric.SetTexture("_BumpMap",weave);
            fabric.SetTextureScale("_BumpMap",new Vector2(4,6));
            fabric.SetFloat("_BumpScale",.45f);
            fabric.EnableKeyword("_NORMALMAP");
        }
        thread=new Material(template); thread.color=new Color(.72f,.49f,.22f);
        thread.SetFloat("_Metallic",.55f);
        brass=new Material(thread); brass.color=new Color(.36f,.23f,.10f);
        var v=new List<Vector3>(); var tri=new List<int>();
        var sv=new List<Vector3>(); var st=new List<int>();
        var pv=new List<Vector3>(); var pt=new List<int>();
        const int columns=8, rows=12;
        for(int side=-1;side<=1;side+=2)
        for(int station=0;station<5;station++)
        {
            float x=side*6.25f, z=-5+station*4.1f;
            Rod(pv,pt,new Vector3(x,0,z),new Vector3(x,3.40f,z),.055f);
            Rod(pv,pt,new Vector3(x-side*.13f,3.17f,z),new Vector3(x+side*.83f,3.17f,z+.08f),.034f);
            Rod(pv,pt,new Vector3(x,0,z),new Vector3(x,.20f,z),.14f);
            int first=v.Count;
            for(int r=0;r<=rows;r++) for(int c=0;c<=columns;c++)
                v.Add(Point(x,z,side,c/(float)columns,r/(float)rows));
            for(int r=0;r<rows;r++) for(int c=0;c<columns;c++)
            {
                int a=first+r*(columns+1)+c;
                tri.AddRange(new[]{a,a+1,a+columns+2,a,a+columns+2,a+columns+1});
            }
            AddReverseFace(v,tri,first);
            foreach(float u in new[]{.10f,.88f})
            {
                int edge=sv.Count;
                for(int r=0;r<=rows;r++)
                {
                    float t=r/(float)rows;
                    sv.Add(Point(x,z,side,u-.012f,t));
                    sv.Add(Point(x,z,side,u+.012f,t));
                    if(r>0) { int a=edge+(r-1)*2; st.AddRange(new[]{a,a+1,a+3,a,a+3,a+2}); }
                }
                AddReverseFace(sv,st,edge);
            }
            // A compass rose woven into each pennant, following the same wind field.
            int emblem=sv.Count;
            for(int j=0;j<16;j++)
            {
                float angle=j*Mathf.PI*2/16, radius=j%2==0?.25f:.085f;
                sv.Add(Point(x,z,side,.5f+Mathf.Cos(angle)*radius,.48f+Mathf.Sin(angle)*radius*.65f));
                sv.Add(Point(x,z,side,.5f+Mathf.Cos(angle)*radius*.72f,.48f+Mathf.Sin(angle)*radius*.47f));
            }
            for(int j=0;j<16;j++)
            {
                int a=emblem+j*2,b=emblem+((j+1)%16)*2;
                st.AddRange(new[]{a,b,b+1,a,b+1,a+1});
            }
            AddReverseFace(sv,st,emblem);
        }
        for(int i=0;i<sv.Count;i++) sv[i]+=Vector3.forward*.025f;
        cloth=Create("Tecido",v,tri,fabric); stitching=Create("Bordado",sv,st,thread);
        spars=Create("Mastros",pv,pt,brass);
        rest=v.ToArray(); stitchRest=sv.ToArray();
        moving=(Vector3[])rest.Clone(); stitchMoving=(Vector3[])stitchRest.Clone();
        normals=cloth.normals; stitchNormals=stitching.normals;
        movingNormals=(Vector3[])normals.Clone(); stitchMovingNormals=(Vector3[])stitchNormals.Clone();
        // The maximum wind displacement is .26 units. Fixed bounds avoid a mesh scan per update.
        var bounds=cloth.bounds; bounds.Expand(.6f); cloth.bounds=bounds;
        bounds=stitching.bounds; bounds.Expand(.6f); stitching.bounds=bounds;
    }

    private static void AddReverseFace(List<Vector3> vertices,List<int> triangles,int first)
    {
        int count=vertices.Count-first, end=triangles.Count;
        int begin=end;
        // Find the first triangle belonging to this patch.
        while(begin>=3 && triangles[begin-3]>=first && triangles[begin-2]>=first && triangles[begin-1]>=first) begin-=3;
        for(int i=0;i<count;i++) vertices.Add(vertices[first+i]+Vector3.forward*.012f);
        for(int i=begin;i<end;i+=3)
        {
            int a=triangles[i]+count,b=triangles[i+1]+count,c=triangles[i+2]+count;
            triangles.AddRange(new[]{c,b,a});
        }
    }

    private static void Rod(List<Vector3> vertices,List<int> triangles,Vector3 a,Vector3 b,float radius)
    {
        Vector3 axis=(b-a).normalized;
        Vector3 u=Vector3.Cross(axis,Vector3.forward).normalized;
        Vector3 v=Vector3.Cross(axis,u).normalized;
        int first=vertices.Count; const int n=8;
        for(int row=0;row<2;row++) for(int i=0;i<n;i++)
        {
            float angle=i*Mathf.PI*2/n;
            vertices.Add((row==0?a:b)+radius*(u*Mathf.Cos(angle)+v*Mathf.Sin(angle)));
        }
        for(int i=0;i<n;i++)
        {
            int j=(i+1)%n;
            triangles.AddRange(new[]{first+i,first+j,first+n+j,first+i,first+n+j,first+n+i});
            if(i>0 && i<n-1) triangles.AddRange(new[]{first,first+i+1,first+i,first+n,first+n+i,first+n+i+1});
        }
    }

    private static Vector3 Point(float x,float z,int side,float u,float t)
    {
        // The top edge is tied to the spar. The free edge bows between
        // stitched seams and curls into a shallow swallowtail.
        float fold=Mathf.Sin(u*Mathf.PI*2+t*1.8f)*.13f*t;
        float notch=.18f*Mathf.Pow(Mathf.Sin(Mathf.PI*u),6)*t*t;
        return new Vector3(x+side*(u*.72f),3.15f-t*(1.28f-.22f*u)+notch,
            z+.07f*u+fold);
    }

    private Mesh Create(string label,List<Vector3> vertices,List<int> triangles,Material material)
    {
        var mesh=new Mesh{name=label}; mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0);
        var uv=new List<Vector2>(vertices.Count);
        foreach(var p in vertices) uv.Add(new Vector2(p.x*.8f,p.y*.8f));
        mesh.SetUVs(0,uv);
        mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds(); mesh.MarkDynamic();
        var part=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
        part.transform.SetParent(transform,false); part.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=part.GetComponent<MeshRenderer>(); renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        return mesh;
    }

    private void Update()
    {
        if(cloth==null) return;
        clock+=Time.deltaTime;
        // 15 Hz is sufficient for these distant cloth surfaces.
        if(clock<nextUpdate) return;
        nextUpdate=clock+(Application.isMobilePlatform?1f/10f:1f/15f);
        Bend(rest,moving); Bend(stitchRest,stitchMoving);
        BendNormals(rest,normals,movingNormals); BendNormals(stitchRest,stitchNormals,stitchMovingNormals);
        cloth.SetVertices(moving,0,moving.Length,MeshUpdateFlags.DontRecalculateBounds); cloth.SetNormals(movingNormals);
        stitching.SetVertices(stitchMoving,0,stitchMoving.Length,MeshUpdateFlags.DontRecalculateBounds); stitching.SetNormals(stitchMovingNormals);
    }

    private void Bend(Vector3[] source,Vector3[] destination)
    {
        for(int i=0;i<source.Length;i++)
        {
            Vector3 p=source[i]; float weight=Mathf.Clamp01((3.15f-p.y)/1.28f);
            p.z+=weight*weight*(.19f*Mathf.Sin(clock*1.8f+p.z*.65f+weight*3f)+
                .07f*Mathf.Sin(clock*3.1f+weight*5f));
            destination[i]=p;
        }
    }

    // Transform rest normals by the inverse transpose of the wind deformation.
    private void BendNormals(Vector3[] points,Vector3[] source,Vector3[] destination)
    {
        for(int i=0;i<points.Length;i++)
        {
            Vector3 p=points[i], n=source[i];
            float raw=(3.15f-p.y)/1.28f, w=Mathf.Clamp01(raw);
            float a=clock*1.8f+p.z*.65f+w*3f, b=clock*3.1f+w*5f;
            float wave=.19f*Mathf.Sin(a)+.07f*Mathf.Sin(b);
            float dw=2*w*wave+w*w*(.57f*Mathf.Cos(a)+.35f*Mathf.Cos(b));
            float dy=raw>0 && raw<1?-dw/1.28f:0;
            float dz=w*w*.19f*.65f*Mathf.Cos(a);
            float nz=n.z/(1+dz);
            destination[i]=new Vector3(n.x,n.y-dy*nz,nz).normalized;
        }
    }

    private void OnDestroy()
    {
        foreach(Object item in new Object[]{cloth,stitching,spars,fabric,thread,brass}) if(item!=null)
        { if(Application.isPlaying) Destroy(item); else DestroyImmediate(item); }
    }
}
