using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Inlaid brass cartography along the edges of the Vigília causeway.
public sealed class NacarVigiliaEngraving : MonoBehaviour
{
    private Mesh mesh;
    private Material material;
    private readonly List<Vector3> vertices=new List<Vector3>();
    private readonly List<int> indices=new List<int>();

    public static void Build(Transform parent)
    {
        var go=new GameObject("Vigília - cartas gravadas nas margens");
        go.transform.SetParent(parent,false);
        go.AddComponent<NacarVigiliaEngraving>().Initialize();
    }

    private void Strip(Vector3 a,Vector3 b,float width)
    {
        Vector3 d=b-a;
        if(d.sqrMagnitude<.000001f) return;
        Vector3 side=new Vector3(-d.z,0,d.x).normalized*width*.5f;
        int n=vertices.Count;
        vertices.Add(a-side); vertices.Add(a+side); vertices.Add(b+side); vertices.Add(b-side);
        indices.Add(n); indices.Add(n+1); indices.Add(n+2);
        indices.Add(n); indices.Add(n+2); indices.Add(n+3);
    }

    private static Vector3 Point(float x,float z) { return new Vector3(x,.055f,z); }

    private void Initialize()
    {
        var source=Resources.Load<Material>("NacarStandard");
        if(source==null) return;
        material=new Material(source);
        material.name="Latão gravado da Vigília";
        material.color=new Color(.38f,.25f,.105f);
        material.SetFloat("_Metallic",.55f);
        material.SetFloat("_Glossiness",.38f);
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*5.15f;
            Strip(Point(x,-7),Point(x,19),.025f);
            Strip(Point(x+side*.18f,-7),Point(x+side*.18f,19),.015f);
            for(int section=0;section<8;section++)
            {
                float z=-6+section*3.4f;
                // Small directional ticks and a compass rose on the outer margin.
                for(int tick=0;tick<8;tick++)
                {
                    float zz=z+tick*.35f;
                    Strip(Point(x+side*.22f,zz),Point(x+side*(tick%4==0?.48f:.34f),zz),.018f);
                }
                float cx=x+side*.83f;
                for(int i=0;i<16;i++)
                {
                    float a=2*Mathf.PI*i/16, b=2*Mathf.PI*(i+1)/16;
                    Strip(Point(cx+.27f*Mathf.Cos(a),z+.27f*Mathf.Sin(a)),
                          Point(cx+.27f*Mathf.Cos(b),z+.27f*Mathf.Sin(b)),.018f);
                }
                for(int i=0;i<8;i++)
                {
                    float a=Mathf.PI*i/4;
                    float r=i%2==0?.42f:.20f;
                    Strip(Point(cx+.07f*Mathf.Cos(a),z+.07f*Mathf.Sin(a)),
                          Point(cx+r*Mathf.Cos(a),z+r*Mathf.Sin(a)),.023f);
                }
            }
        }
        mesh=new Mesh { name="Gravações cartográficas da Vigília" };
        mesh.SetVertices(vertices); mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=true;
    }

    private void OnDestroy()
    {
        if(mesh!=null) Destroy(mesh);
        if(material!=null) Destroy(material);
    }
}
