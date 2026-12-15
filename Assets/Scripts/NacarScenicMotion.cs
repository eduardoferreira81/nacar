using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Small animated instruments and mineral fragments along the outside of a route.
public sealed class NacarScenicMotion : MonoBehaviour
{
    private readonly List<Object> owned=new List<Object>();
    private readonly List<Transform> rotors=new List<Transform>();
    private readonly List<Transform> fragments=new List<Transform>();
    private readonly List<Vector3> homes=new List<Vector3>();
    private float elapsed;
    private float speed;

    public static void Build(string region,Transform parent)
    {
        if(region!="vigilia" && region!="agulhas" && region!="tormentas" && region!="espiral") return;
        var root=new GameObject("Movimento ambiental - "+region);
        root.transform.SetParent(parent,false);
        root.AddComponent<NacarScenicMotion>().Initialize(region);
    }

    private void Initialize(string region)
    {
        bool crystal=region=="agulhas", storm=region=="tormentas", spiral=region=="espiral";
        speed=storm?1.5f:crystal?.75f:spiral?.45f:.6f;
        Color glow=storm?new Color(.38f,.59f,1f):crystal?new Color(.30f,.85f,1f):
            spiral?new Color(1f,.72f,.32f):new Color(.31f,.92f,.72f);
        var template=Resources.Load<Material>("NacarStandard");
        if(template==null) return;
        var metal=new Material(template);
        metal.color=new Color(.65f,.46f,.24f); metal.SetFloat("_Metallic",.75f);
        var luminous=new Material(template);
        luminous.color=glow; luminous.EnableKeyword("_EMISSION");
        luminous.SetColor("_EmissionColor",glow*.55f);
        owned.Add(metal); owned.Add(luminous);
        Mesh ring=RingMesh(), shard=ShardMesh();
        owned.Add(ring); owned.Add(shard);
        int count=spiral?2:3;
        for(int i=0;i<count;i++)
        {
            // Keep all moving objects outside the central battle formation.
            var anchor=new GameObject("Marco móvel "+(i+1)).transform;
            anchor.SetParent(transform,false);
            anchor.localPosition=new Vector3(i==1?9f:-8.5f,2.6f+i*.22f,spiral?5f+i*5f:2f+i*7f);
            var rotor=new GameObject("Anel orbital").transform;
            rotor.SetParent(anchor,false);
            rotor.localRotation=Quaternion.Euler(spiral?65f:25f,0,18f);
            AddMesh(rotor,ring,metal,Vector3.one*(spiral?1.15f:.78f));
            rotors.Add(rotor);
            for(int j=0;j<3;j++)
            {
                var fragment=new GameObject("Fragmento luminoso").transform;
                fragment.SetParent(anchor,false);
                float angle=j*Mathf.PI*2f/3f;
                fragment.localPosition=new Vector3(Mathf.Cos(angle)*.62f,.2f+j*.16f,Mathf.Sin(angle)*.62f);
                fragment.localScale=new Vector3(.11f,.23f,.11f)*(storm?1.15f:1f);
                AddMesh(fragment,shard,luminous,Vector3.one);
                fragments.Add(fragment); homes.Add(fragment.localPosition);
            }
        }
    }

    private static void AddMesh(Transform parent,Mesh mesh,Material material,Vector3 scale)
    {
        var part=new GameObject("Superfície",typeof(MeshFilter),typeof(MeshRenderer));
        part.transform.SetParent(parent,false); part.transform.localScale=scale;
        part.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=material; renderer.shadowCastingMode=ShadowCastingMode.Off;
    }

    private static Mesh RingMesh()
    {
        const int n=40,m=6;
        var vertices=new Vector3[n*m]; var triangles=new int[n*m*6];
        for(int i=0;i<n;i++) for(int j=0;j<m;j++)
        {
            float a=2*Mathf.PI*i/n,b=2*Mathf.PI*j/m,r=1+.035f*Mathf.Cos(b);
            vertices[i*m+j]=new Vector3(r*Mathf.Cos(a),.035f*Mathf.Sin(b),r*Mathf.Sin(a));
            int k=(i*m+j)*6,x=i*m+j,y=((i+1)%n)*m+j,z=i*m+(j+1)%m,w=((i+1)%n)*m+(j+1)%m;
            triangles[k]=x; triangles[k+1]=z; triangles[k+2]=y;
            triangles[k+3]=z; triangles[k+4]=w; triangles[k+5]=y;
        }
        var mesh=new Mesh{name="Anel ambiental",vertices=vertices,triangles=triangles};
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    private static Mesh ShardMesh()
    {
        var mesh=new Mesh{name="Fragmento ambiental",
            vertices=new[]{Vector3.up,Vector3.down,Vector3.right,Vector3.forward,Vector3.left,Vector3.back},
            triangles=new[]{0,3,2,0,4,3,0,5,4,0,2,5,1,2,3,1,3,4,1,4,5,1,5,2}};
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    private void Update()
    {
        elapsed+=Time.deltaTime*speed;
        for(int i=0;i<rotors.Count;i++)
            rotors[i].localRotation=Quaternion.Euler(25f+Mathf.Sin(elapsed*.4f+i)*7f,elapsed*22f+i*35f,18f);
        for(int i=0;i<fragments.Count;i++)
        {
            Vector3 home=homes[i];
            fragments[i].localPosition=home+Vector3.up*(Mathf.Sin(elapsed*1.3f+i*.9f)*.15f);
            fragments[i].localRotation=Quaternion.Euler(0,elapsed*35f+i*30f,Mathf.Sin(elapsed+i)*12f);
        }
    }

    private void OnDestroy()
    {
        foreach(Object resource in owned) if(resource!=null)
        {
            if(Application.isPlaying) Destroy(resource);
            else DestroyImmediate(resource);
        }
    }
}
