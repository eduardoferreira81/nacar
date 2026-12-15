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
