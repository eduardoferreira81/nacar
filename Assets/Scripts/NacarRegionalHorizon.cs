using System;
using System.Collections.Generic;
using UnityEngine;

// Distant scenery is world geometry so it retains parallax during route travel.
public static class NacarRegionalHorizon
{
    private sealed class Geometry
    {
        public readonly List<Vector3> vertices=new List<Vector3>();
        public readonly List<int> triangles=new List<int>();
        public void Rock(Vector3 center,float radius,float height,float tip,System.Random random)
        {
            const int sides=9;
            int start=vertices.Count;
            float[] irregular=new float[sides];
            for(int i=0;i<sides;i++) irregular[i]=.76f+(float)random.NextDouble()*.35f;
            float[] levels={0f,.36f,.74f,1f};
            float[] widths={.82f,1f,.50f,tip};
            for(int row=0;row<4;row++)
                for(int i=0;i<sides;i++)
                {
                    float angle=i*Mathf.PI*2f/sides;
                    float r=radius*widths[row]*irregular[i];
                    vertices.Add(center+new Vector3(Mathf.Cos(angle)*r,height*levels[row],Mathf.Sin(angle)*r));
                }
            for(int row=0;row<3;row++)
                for(int i=0;i<sides;i++)
                {
                    int a=start+row*sides+i,b=start+row*sides+(i+1)%sides;
                    triangles.Add(a);triangles.Add(a+sides);triangles.Add(b);
                    triangles.Add(b);triangles.Add(a+sides);triangles.Add(b+sides);
                }
        }
        public void Ring(Vector3 center,float radius,float thickness)
        {
            const int segments=40,sides=5;
            int start=vertices.Count;
            for(int i=0;i<segments;i++)
                for(int j=0;j<sides;j++)
                {
                    float a=i*Mathf.PI*2/segments,b=j*Mathf.PI*2/sides;
                    float r=radius+thickness*Mathf.Cos(b);
                    vertices.Add(center+new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),thickness*Mathf.Sin(b)));
                }
            for(int i=0;i<segments;i++)
                for(int j=0;j<sides;j++)
                {
                    int a=start+i*sides+j,b=start+((i+1)%segments)*sides+j;
                    int c=start+i*sides+(j+1)%sides,d=start+((i+1)%segments)*sides+(j+1)%sides;
                    triangles.Add(a);triangles.Add(b);triangles.Add(c);
                    triangles.Add(c);triangles.Add(b);triangles.Add(d);
                }
        }
        public void Mesa(Vector3 center,float radius,float depth,float height,float lean,float crown,System.Random random)
        {
            int sides=11+random.Next(5), start=vertices.Count;
            float[] radial=new float[sides], erosion=new float[sides];
            for(int i=0;i<sides;i++)
            {
                radial[i]=.72f+(float)random.NextDouble()*.45f;
                erosion[i]=(float)random.NextDouble()*.12f;
            }
            float[] levels={0f,.25f,.48f,.52f,.79f,1f};
            float[] widths={.72f,1f,.87f,.92f,.48f,crown};
            for(int row=0;row<levels.Length;row++)
                for(int i=0;i<sides;i++)
                {
                    float angle=i*Mathf.PI*2f/sides;
                    float r=radial[i]*widths[row];
                    float level=levels[row]-(row==0?0f:erosion[i]*levels[row]);
                    vertices.Add(center+new Vector3(Mathf.Cos(angle)*radius*r+lean*levels[row],
                        height*level,Mathf.Sin(angle)*depth*r));
                }
            for(int row=0;row<levels.Length-1;row++)
                for(int i=0;i<sides;i++)
                {
                    int a=start+row*sides+i,b=start+row*sides+(i+1)%sides;
                    triangles.Add(a);triangles.Add(a+sides);triangles.Add(b);
                    triangles.Add(b);triangles.Add(a+sides);triangles.Add(b+sides);
                }
            int cap=vertices.Count;
            vertices.Add(center+new Vector3(lean,height*.96f,0));
            int last=start+(levels.Length-1)*sides;
            for(int i=0;i<sides;i++)
            { triangles.Add(last+i);triangles.Add(cap);triangles.Add(last+(i+1)%sides); }
        }
        public void Attach(Transform parent,string name,Color color,float metallic,bool emission=false,bool faceted=false,float haze=0f)
        {
            if(vertices.Count==0) return;
            var go=new GameObject(name);
            go.transform.SetParent(parent,false);
            var mesh=new Mesh{name=name};
            if(faceted)
            {
                var flat=new List<Vector3>(triangles.Count);
                var indices=new List<int>(triangles.Count);
                foreach(int index in triangles){indices.Add(flat.Count);flat.Add(vertices[index]);}
                mesh.SetVertices(flat);mesh.SetTriangles(indices,0);
            }
            else {mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);}
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var material=new Material(Resources.Load<Material>("NacarStandard"));
            var ownership=parent.GetComponent<NacarHorizonResources>();
            if(ownership!=null) { ownership.owned.Add(mesh); ownership.owned.Add(material); }
            material.color=color; material.SetFloat("_Metallic",metallic);
            if(emission){material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",color*.35f);}
            else if(haze>0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor",color*haze);
            }
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
    public static GameObject Build(string style,Transform parent)
    {
        var root=new GameObject("Horizonte 3D - "+style);
        root.transform.SetParent(parent,false);
        root.AddComponent<NacarHorizonResources>();
        int seed=style=="vigilia"?481:style=="agulhas"?592:style=="tormentas"?713:824;
        var random=new System.Random(seed);
        var stone=new Geometry();var distant=new Geometry();var middle=new Geometry();
        var detail=new Geometry();var rings=new Geometry();
        bool storm=style=="tormentas",spiral=style=="espiral",vigil=style=="vigilia";
        // Overlapping ridges at different depths leave gaps for the sky.
        for(int i=0;i<13;i++)
        {
            float x=-62+i*10.5f+(float)random.NextDouble()*3f;
            float z=53+(float)random.NextDouble()*15;
            float y=-20+(float)random.NextDouble()*3;
            float h=8+(float)random.NextDouble()*13;
            float radius=5+(float)random.NextDouble()*6;
            float crown=spiral || vigil ? .32f+(float)random.NextDouble()*.22f : .08f+(float)random.NextDouble()*.20f;
            distant.Mesa(new Vector3(x,y,z),radius,radius*.68f,h,
                ((float)random.NextDouble()-.5f)*5f,crown,random);
            if(!vigil && i%3==0)
                detail.Rock(new Vector3(x,y+h*.78f,z),.65f,h*.26f,.025f,random);
        }
        for(int i=0;i<8;i++)
        {
            float x=-57+i*16+(float)random.NextDouble()*5;
            middle.Mesa(new Vector3(x,-21,44+(float)random.NextDouble()*5),
                4+(float)random.NextDouble()*5,4,6+(float)random.NextDouble()*6,
                (float)random.NextDouble()*3,.36f,random);
        }
        // Near silhouettes differ by region and remain behind the encounter.
        for(int i=0;i<9;i++)
        {
            float x=-38+i*9.5f+(float)random.NextDouble()*2f;
            float z=35+(float)random.NextDouble()*5;
            float y=-19f+(float)random.NextDouble()*3f;
            if(style=="agulhas")
            {
                float height=12+(float)random.NextDouble()*9;
                stone.Rock(new Vector3(x,y,z),3.7f,height,.015f,random);
                detail.Rock(new Vector3(x,y+height*.75f,z),.38f,height*.23f,.015f,random);
            }
            else if(storm)
            {
                float height=8+(float)random.NextDouble()*7;
                stone.Mesa(new Vector3(x,y,z),5.2f,3.8f,height,2.5f,.18f,random);
                if(i%2==0) rings.Ring(new Vector3(x+2.5f,y+height+1,z),1.15f,.065f);
            }
            else
            {
                float height=6+(float)random.NextDouble()*6;
                stone.Mesa(new Vector3(x,y,z),5.4f,3.5f,height,.5f,.61f,random);
                if(spiral && i%2==0)
                {
                    rings.Ring(new Vector3(x,y+height+.6f,z),1.3f,.095f);
                    rings.Ring(new Vector3(x,y+height+.6f,z+.08f),.92f,.05f);
                }
            }
        }
        if(spiral || storm)
        {
            for(int i=-2;i<=2;i++)
            {
                var center=new Vector3(i*12,4+Mathf.Abs(i)*1.2f,52+Mathf.Abs(i)*2);
                rings.Ring(center,2.8f,.12f);
                rings.Ring(center,2.2f,.055f);
            }
        }
        Color rock=vigil?new Color(.34f,.45f,.46f):storm?new Color(.25f,.29f,.43f):spiral?new Color(.41f,.46f,.43f):new Color(.29f,.37f,.49f);
        Color glow=storm?new Color(.32f,.65f,.94f):spiral?new Color(.44f,.85f,.70f):new Color(.39f,.76f,.78f);
        // Blend successive depth layers toward the regional sky color.
        Color haze=storm?new Color(.55f,.61f,.77f):spiral?new Color(.68f,.69f,.61f):new Color(.57f,.70f,.76f);
        distant.Attach(root.transform,"Ilhas ao longe",Color.Lerp(rock,haze,.70f)*.75f,.02f,false,true,.10f);
        middle.Attach(root.transform,"Ilhas intermediárias",Color.Lerp(rock,haze,.43f)*.85f,.04f,false,true,.06f);
        stone.Attach(root.transform,"Ilhas próximas",Color.Lerp(rock,haze,.16f),.08f,false,true);
        detail.Attach(root.transform,"Cristais do horizonte",glow,.34f,true);
        rings.Attach(root.transform,"Instrumentos distantes",new Color(.71f,.53f,.29f),.66f);
        return root;
    }
}
