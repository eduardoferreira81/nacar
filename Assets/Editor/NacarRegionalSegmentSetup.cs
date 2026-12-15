using System;
using UnityEditor;
using UnityEngine;

// Straight extensions for the two causeways. End vertices meet at eight-unit intervals.
public static class NacarRegionalSegmentSetup
{
    const string MeshFolder="Assets/Art/Environments/Scenery";
    const string Prefabs="Assets/Resources/Campaign/Scenery/";

    public static void BuildFromCommandLine()
    {
        try
        {
            Build("Agulhas", "TrechoAgulhas", "Assets/Art/Environments/Agulhas/Materials/agulhas-path.mat",
                "Assets/Art/Environments/Agulhas/Materials/agulhas-basalt.mat", "Assets/Art/Environments/Agulhas/Materials/agulhas-brass.mat", 3.2f);
            Build("Tormentas", "TrechoTormentas", "Assets/Art/Environments/Tormentas/Materials/tormentas-paving.mat",
                "Assets/Art/Environments/Tormentas/Materials/tormentas-rock.mat", "Assets/Art/Environments/Tormentas/Materials/tormentas-metal.mat", 3f);
            BuildNeedlesTerminus();
            foreach(string path in new[]{"Campaign/Arenas/AgulhasRoute3D","Campaign/Arenas/TormentasRoute3D"})
            {
                var arena=Resources.Load<GameObject>(path);
                if(arena==null) throw new InvalidOperationException("Arena ausente: "+path);
                foreach(var r in arena.GetComponentsInChildren<Renderer>(true))
                    if(r.name.IndexOf("Path",StringComparison.OrdinalIgnoreCase)>=0 || r.name.IndexOf("Paving",StringComparison.OrdinalIgnoreCase)>=0)
                        Debug.Log("NACAR_ROUTE_FLOOR "+path+" "+r.name+" bounds="+r.bounds);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_REGIONAL_SEGMENTS_READY");
            if(Application.isBatchMode) EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); if(Application.isBatchMode) EditorApplication.Exit(1); else throw; }
    }

    static void BuildNeedlesTerminus()
    {
        var floor=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Agulhas/Materials/agulhas-path.mat");
        var rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Agulhas/Materials/agulhas-basalt.mat");
        var metal=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/Agulhas/Materials/agulhas-brass.mat");
        if(floor==null || rock==null || metal==null) throw new InvalidOperationException("Materiais do terminal ausentes.");
        var root=new GameObject("Terminal das Agulhas");
        try
        {
            // The first row matches the last repeated segment. The path widens into a rounded landing.
            float[] z={0,1.5f,3.6f,5.8f,7.3f,8.1f};
            float[] width={3.2f,4.1f,5.1f,4.7f,3.1f,.35f};
            var top=new Vector3[z.Length*2];
            for(int i=0;i<z.Length;i++)
            {
                top[2*i]=new Vector3(-width[i],0,z[i]);
                top[2*i+1]=new Vector3(width[i],0,z[i]);
            }
            var faces=new System.Collections.Generic.List<int>();
            for(int i=0;i<z.Length-1;i++)
            {
                int a=i*2;
                faces.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});
            }
            Add(root,"Pouso de pedra","Agulhas-terminal-piso",top,faces.ToArray(),floor);
            // A sloped basalt foundation joins the landing and descends below the route.
            var sides=new Vector3[z.Length*6];
            faces.Clear();
            for(int side=0;side<2;side++)
            {
                float sign=side==0?-1:1;
                for(int i=0;i<z.Length;i++)
                {
                    int a=side*z.Length*3+i*3;
                    sides[a]=new Vector3(sign*width[i],-.015f,z[i]);
                    sides[a+1]=new Vector3(sign*(width[i]+.35f),-.42f,z[i]);
                    sides[a+2]=new Vector3(sign*width[i]*.70f,-4.5f,z[i]-.25f);
                    if(i==z.Length-1) continue;
                    int[] f={a,a+3,a+1,a+1,a+3,a+4,a+1,a+4,a+2,a+2,a+4,a+5};
                    if(side==0) Array.Reverse(f);
                    faces.AddRange(f);
                }
            }
            Add(root,"Fundação de basalto","Agulhas-terminal-rocha",sides,faces.ToArray(),rock);
            // Flush radial engravings distinguish the landing from the approach.
            var marks=new System.Collections.Generic.List<Vector3>();
            var triangles=new System.Collections.Generic.List<int>();
            for(int i=0;i<20;i++)
            {
                float angle=Mathf.PI*2*i/20;
                float inner=1.18f,outer=i%5==0?2.55f:1.65f;
                var center=new Vector3(0,.009f,4.4f);
                var radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                var tangent=new Vector3(-radial.z,0,radial.x)*.035f;
                int a=marks.Count;
                marks.Add(center+radial*inner-tangent); marks.Add(center+radial*inner+tangent);
                marks.Add(center+radial*outer-tangent); marks.Add(center+radial*outer+tangent);
                triangles.AddRange(new[]{a,a+1,a+2,a+1,a+3,a+2});
            }
            Add(root,"Graduação do pouso","Agulhas-terminal-graduacao",marks.ToArray(),triangles.ToArray(),metal);
            // A broken brass rim follows the landing silhouette.
            for(int side=-1;side<=1;side+=2)
            for(int i=0;i<z.Length-1;i++)
            {
                var a=new Vector3(side*(width[i]-.12f),.025f,z[i]);
                var b=new Vector3(side*(width[i+1]-.12f),.025f,z[i+1]);
                var rim=GameObject.CreatePrimitive(PrimitiveType.Cube);
                rim.name="Friso do pouso";
                rim.transform.SetParent(root.transform,false);
                rim.transform.localPosition=(a+b)*.5f;
                rim.transform.localRotation=Quaternion.FromToRotation(Vector3.forward,b-a);
                rim.transform.localScale=new Vector3(.065f,.025f,(b-a).magnitude);
                UnityEngine.Object.DestroyImmediate(rim.GetComponent<Collider>());
                rim.GetComponent<Renderer>().sharedMaterial=metal;
            }
            PrefabUtility.SaveAsPrefabAsset(root,Prefabs+"TerminalAgulhas.prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    static void Build(string key,string name,string floorPath,string rockPath,string metalPath,float halfWidth)
    {
        var floor=AssetDatabase.LoadAssetAtPath<Material>(floorPath);
        var rock=AssetDatabase.LoadAssetAtPath<Material>(rockPath);
        var metal=AssetDatabase.LoadAssetAtPath<Material>(metalPath);
        if(floor==null || rock==null || metal==null) throw new InvalidOperationException("Materiais ausentes: "+key);
        var root=new GameObject(name);
        try
        {
            Add(root,"Piso contínuo",key+"-piso",new[]{new Vector3(-halfWidth,0,-4),new Vector3(-halfWidth,0,4),
                new Vector3(halfWidth,0,4),new Vector3(halfWidth,0,-4)},new[]{0,1,2,0,2,3},floor);
            for(int side=-1;side<=1;side+=2)
            {
                var vertices=new Vector3[6];
                float[] x={halfWidth,halfWidth+.18f,halfWidth+.8f}, y={0,-.35f,-1.8f};
                for(int i=0;i<3;i++)
                {
                    vertices[i*2]=new Vector3(side*x[i],y[i],-4);
                    vertices[i*2+1]=new Vector3(side*x[i],y[i],4);
                }
                int[] faces={0,1,2,1,3,2,2,3,4,3,5,4};
                if(side<0) Array.Reverse(faces);
                Add(root,"Borda de rocha "+side,key+"-borda-"+side,vertices,faces,rock);
                var strip=GameObject.CreatePrimitive(PrimitiveType.Cube);
                strip.name="Friso "+side;
                strip.transform.SetParent(root.transform,false);
                strip.transform.localPosition=new Vector3(side*(halfWidth-.15f),.008f,0);
                strip.transform.localScale=new Vector3(.065f,.016f,8);
                UnityEngine.Object.DestroyImmediate(strip.GetComponent<Collider>());
                strip.GetComponent<Renderer>().sharedMaterial=metal;
            }
            PrefabUtility.SaveAsPrefabAsset(root,Prefabs+name+".prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    static void Add(GameObject root,string label,string key,Vector3[] vertices,int[] triangles,Material material)
    {
        string path=MeshFolder+"/"+key+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool exists=mesh!=null;
        if(!exists) mesh=new Mesh {name=key};
        mesh.Clear(); mesh.vertices=vertices; mesh.triangles=triangles;
        var uv=new Vector2[vertices.Length];
        for(int i=0;i<uv.Length;i++) uv[i]=new Vector2(vertices[i].x,vertices[i].z)*.18f;
        mesh.uv=uv; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if(exists) EditorUtility.SetDirty(mesh); else AssetDatabase.CreateAsset(mesh,path);
        var part=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
        part.transform.SetParent(root.transform,false);
        part.GetComponent<MeshFilter>().sharedMesh=mesh;
        part.GetComponent<MeshRenderer>().sharedMaterial=material;
    }
}
