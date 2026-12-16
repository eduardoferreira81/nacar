using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Shallow architectural inlays along the margins of each arena.
public sealed class NacarRegionalInlays : MonoBehaviour
{
    private readonly List<Object> owned=new List<Object>();

    public static void Build(string region,Transform parent)
    {
        var root=new GameObject("Incrustações da margem - "+region);
        root.transform.SetParent(parent,false);
        root.AddComponent<NacarRegionalInlays>().Initialize(region);
    }

    private void Initialize(string region)
    {
        Material template=Resources.Load<Material>("NacarStandard");
        if(template==null) return;
        Color accent=region=="agulhas"?new Color(.39f,.70f,.82f):region=="tormentas"?new Color(.46f,.52f,.78f):
            region=="espiral"?new Color(.77f,.58f,.31f):new Color(.38f,.64f,.57f);
        var metal=new Material(template); metal.color=accent; metal.SetFloat("_Metallic",.58f);
        metal.SetFloat("_Glossiness",.48f); owned.Add(metal);
        var mesh=new Mesh{name="Incrustações gravadas"};
        var vertices=new List<Vector3>(); var triangles=new List<int>();
        bool spiral=region=="espiral";
        int count=spiral?4:8;
        for(int i=0;i<count;i++)
        {
            int side=i%2==0?-1:1;
            float z=spiral?-5f+(i/2)*10f:-5f+(i/2)*7.2f;
            float x=side*(region=="agulhas"?4.2f:6.2f);
            Vector3 center=new Vector3(x,region=="vigilia"?.04f:.075f,z);
            float angle=region=="tormentas"?Mathf.PI/4f:0f;
            for(int j=0;j<12;j++)
            {
                float a=angle+Mathf.PI*2*j/12f;
                Vector3 dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                float length=(j%3==0?.68f:.43f)*(spiral?1.15f:1f);
                Vector3 tangent=new Vector3(-dir.z,0,dir.x)*.025f;
                Vector3 start=center+dir*.20f, end=center+dir*length;
                int n=vertices.Count;
                vertices.Add(start-tangent); vertices.Add(start+tangent); vertices.Add(end+tangent*.45f); vertices.Add(end-tangent*.45f);
                triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2); triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
            }
        }
        mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); owned.Add(mesh);
        var surface=new GameObject("Gravações",typeof(MeshFilter),typeof(MeshRenderer));
        surface.transform.SetParent(transform,false);
        surface.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=surface.GetComponent<MeshRenderer>(); renderer.sharedMaterial=metal;
        renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=true;
    }

    private void OnDestroy()
    {
        foreach(Object resource in owned) if(resource!=null) Destroy(resource);
    }
}
